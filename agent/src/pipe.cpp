#include "pipe.h"

#include <windows.h>

#include <cstdint>
#include <cstring>
#include <string>
#include <thread>

namespace {
constexpr uint32_t kCmdPing = 1;
constexpr uint32_t kCmdReadMemory = 2;
constexpr uint32_t kCmdWriteMemory = 3;

constexpr uint32_t kStatusOk = 0;
constexpr uint32_t kStatusBadCommand = 1;
constexpr uint32_t kStatusBadAddress = 2;
constexpr uint32_t kStatusTooLarge = 3;

constexpr uint32_t kMaxTransfer = 64 * 1024;

volatile bool g_running = false;
std::thread g_thread;
std::wstring g_pipeName;

bool ReadAll(HANDLE pipe, void* buffer, size_t size) {
    auto* out = static_cast<char*>(buffer);
    while (size > 0) {
        DWORD read = 0;
        if (!ReadFile(pipe, out, static_cast<DWORD>(size), &read, nullptr) || read == 0)
            return false;
        out += read;
        size -= read;
    }
    return true;
}

bool WriteAll(HANDLE pipe, const void* buffer, size_t size) {
    auto* in = static_cast<const char*>(buffer);
    while (size > 0) {
        DWORD written = 0;
        if (!WriteFile(pipe, in, static_cast<DWORD>(size), &written, nullptr) || written == 0)
            return false;
        in += written;
        size -= written;
    }
    return true;
}

bool IsReadable(const void* address, size_t size) {
    MEMORY_BASIC_INFORMATION info;
    if (VirtualQuery(address, &info, sizeof(info)) == 0)
        return false;

    if (info.State != MEM_COMMIT)
        return false;

    const auto protect = info.Protect;
    return (protect & (PAGE_READONLY | PAGE_READWRITE | PAGE_WRITECOPY | PAGE_EXECUTE_READ |
                       PAGE_EXECUTE_READWRITE | PAGE_EXECUTE_WRITECOPY)) != 0;
}

void ReplyStatus(HANDLE pipe, uint32_t status, const void* data, uint32_t size) {
    WriteAll(pipe, &status, sizeof(status));
    WriteAll(pipe, &size, sizeof(size));
    if (size > 0)
        WriteAll(pipe, data, size);
}

void ServeClient(HANDLE pipe) {
    while (g_running) {
        uint32_t command = 0;
        if (!ReadAll(pipe, &command, sizeof(command)))
            return;

        switch (command) {
            case kCmdPing: {
                const char reply[] = "PONG";
                ReplyStatus(pipe, kStatusOk, reply, 4);
                break;
            }

            case kCmdReadMemory: {
                uint64_t address = 0;
                uint32_t size = 0;
                if (!ReadAll(pipe, &address, sizeof(address)) || !ReadAll(pipe, &size, sizeof(size)))
                    return;

                if (size > kMaxTransfer) {
                    ReplyStatus(pipe, kStatusTooLarge, nullptr, 0);
                    break;
                }

                if (!IsReadable(reinterpret_cast<const void*>(address), size)) {
                    ReplyStatus(pipe, kStatusBadAddress, nullptr, 0);
                    break;
                }

                ReplyStatus(pipe, kStatusOk, reinterpret_cast<const void*>(address), size);
                break;
            }

            case kCmdWriteMemory: {
                uint64_t address = 0;
                uint32_t size = 0;
                if (!ReadAll(pipe, &address, sizeof(address)) || !ReadAll(pipe, &size, sizeof(size)))
                    return;

                if (size > kMaxTransfer) {
                    ReplyStatus(pipe, kStatusTooLarge, nullptr, 0);
                    break;
                }

                char buffer[kMaxTransfer];
                if (!ReadAll(pipe, buffer, size))
                    return;

                if (!IsReadable(reinterpret_cast<const void*>(address), size)) {
                    ReplyStatus(pipe, kStatusBadAddress, nullptr, 0);
                    break;
                }

                std::memcpy(reinterpret_cast<void*>(address), buffer, size);
                ReplyStatus(pipe, kStatusOk, nullptr, 0);
                break;
            }

            default:
                ReplyStatus(pipe, kStatusBadCommand, nullptr, 0);
                break;
        }
    }
}

void PipeThread() {
    while (g_running) {
        HANDLE pipe = CreateNamedPipeW(g_pipeName.c_str(), PIPE_ACCESS_DUPLEX,
                                       PIPE_TYPE_BYTE | PIPE_READMODE_BYTE | PIPE_WAIT, 1, 4096, 4096, 0,
                                       nullptr);
        if (pipe == INVALID_HANDLE_VALUE) {
            Sleep(200);
            continue;
        }

        const BOOL connected = ConnectNamedPipe(pipe, nullptr)
                                   ? TRUE
                                   : GetLastError() == ERROR_PIPE_CONNECTED;

        if (connected)
            ServeClient(pipe);

        DisconnectNamedPipe(pipe);
        CloseHandle(pipe);
    }
}
}  // namespace

void StartPipeServer() {
    if (g_running)
        return;

    g_pipeName = L"\\\\.\\pipe\\OasisReborn.Agent." + std::to_wstring(GetCurrentProcessId());
    g_running = true;
    g_thread = std::thread(PipeThread);
    g_thread.detach();
}

void StopPipeServer() {
    g_running = false;
}
