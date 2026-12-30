#pragma once

// Redirects the client's Winsock connect() to the local proxy (127.0.0.1:<port>).
void InstallSocketHook(unsigned short proxyPort);
void RemoveSocketHook();
