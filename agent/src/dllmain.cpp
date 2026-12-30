#include <windows.h>

#include <cstdlib>

#include "hook.h"
#include "pipe.h"

namespace {
unsigned short ReadProxyPort() {
    wchar_t value[16] = {0};
    const DWORD length = GetEnvironmentVariableW(L"OASISREBORN_PROXY_PORT", value, 16);
    if (length == 0 || length >= 16)
        return 0;

    const int port = _wtoi(value);
    return port > 0 && port <= 65535 ? static_cast<unsigned short>(port) : 0;
}
}  // namespace

BOOL APIENTRY DllMain(HMODULE module, DWORD reason, LPVOID) {
    switch (reason) {
        case DLL_PROCESS_ATTACH:
            DisableThreadLibraryCalls(module);
            StartPipeServer();
            InstallSocketHook(ReadProxyPort());
            break;

        case DLL_PROCESS_DETACH:
            RemoveSocketHook();
            StopPipeServer();
            break;

        default:
            break;
    }

    return TRUE;
}
