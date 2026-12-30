#pragma once

// Starts the named pipe server the bot talks to: \\.\pipe\OasisReborn.Agent.<pid>
void StartPipeServer();
void StopPipeServer();
