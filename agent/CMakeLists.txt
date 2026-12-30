cmake_minimum_required(VERSION 3.20)
project(OasisRebornAgent LANGUAGES C CXX)

set(CMAKE_CXX_STANDARD 20)
set(CMAKE_CXX_STANDARD_REQUIRED ON)

# The game client is 32-bit: the agent must be Win32 (x86).
if(NOT CMAKE_SIZEOF_VOID_P EQUAL 4)
  message(FATAL_ERROR "OasisRebornAgent must be built as Win32 (x86). Use: cmake -A Win32")
endif()

# MinHook has no CMakeLists, so fetch its sources and compile them with us.
include(FetchContent)
FetchContent_Declare(
  minhook
  GIT_REPOSITORY https://github.com/TsudaKageyu/minhook.git
  GIT_TAG v1.3.4
  GIT_SHALLOW TRUE
)
FetchContent_MakeAvailable(minhook)

add_library(minhook STATIC
  ${minhook_SOURCE_DIR}/src/buffer.c
  ${minhook_SOURCE_DIR}/src/hook.c
  ${minhook_SOURCE_DIR}/src/trampoline.c
  ${minhook_SOURCE_DIR}/src/hde/hde32.c
  ${minhook_SOURCE_DIR}/src/hde/hde64.c
)
target_include_directories(minhook PUBLIC ${minhook_SOURCE_DIR}/include ${minhook_SOURCE_DIR}/src)

add_library(OasisRebornAgent SHARED
  src/dllmain.cpp
  src/pipe.cpp
  src/hook.cpp
)

target_include_directories(OasisRebornAgent PRIVATE src)
target_compile_definitions(OasisRebornAgent PRIVATE UNICODE _UNICODE WIN32_LEAN_AND_MEAN NOMINMAX)
target_link_libraries(OasisRebornAgent PRIVATE minhook ws2_32)
