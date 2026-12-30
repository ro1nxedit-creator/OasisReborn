#include "hook.h"

#include <winsock2.h>
#include <ws2tcpip.h>

#include <MinHook.h>

namespace {
using ConnectFn = int(WSAAPI*)(SOCKET, const struct sockaddr*, int);

ConnectFn g_originalConnect = nullptr;
unsigned short g_proxyPort = 0;
bool g_installed = false;

int WSAAPI HookedConnect(SOCKET s, const struct sockaddr* name, int namelen) {
    if (name != nullptr && name->sa_family == AF_INET && g_proxyPort != 0) {
        sockaddr_in redirect = *reinterpret_cast<const sockaddr_in*>(name);
        redirect.sin_addr.s_addr = htonl(INADDR_LOOPBACK);
        redirect.sin_port = htons(g_proxyPort);
        return g_originalConnect(s, reinterpret_cast<const sockaddr*>(&redirect), sizeof(redirect));
    }

    return g_originalConnect(s, name, namelen);
}
}  // namespace

void InstallSocketHook(unsigned short proxyPort) {
    if (g_installed)
        return;

    g_proxyPort = proxyPort;

    if (MH_Initialize() != MH_OK)
        return;

    // ws2_32 may not be loaded yet when the agent attaches; load it ourselves.
    LoadLibraryW(L"ws2_32.dll");

    if (MH_CreateHookApi(L"ws2_32.dll", "connect", reinterpret_cast<LPVOID>(&HookedConnect),
                         reinterpret_cast<LPVOID*>(&g_originalConnect)) != MH_OK)
        return;

    if (MH_EnableHook(MH_ALL_HOOKS) != MH_OK)
        return;

    g_installed = true;
}

void RemoveSocketHook() {
    if (!g_installed)
        return;

    MH_DisableHook(MH_ALL_HOOKS);
    MH_Uninitialize();
    g_installed = false;
}
