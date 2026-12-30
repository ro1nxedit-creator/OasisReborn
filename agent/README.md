# OasisReborn Agent

The small 32-bit native piece that runs inside the Silkroad client:

- redirects the client's Winsock `connect()` to the local proxy (`127.0.0.1:$OASISREBORN_PROXY_PORT`)
- serves a named pipe (`\\.\pipe\OasisReborn.Agent.<pid>`) the bot uses to read and write the client's memory

Build (Win32 / x86):

```shell
cmake -S agent -B agent/build -A Win32
cmake --build agent/build --config Release
```

The launcher sets `OASISREBORN_PROXY_PORT` before starting the client and injects the DLL.
