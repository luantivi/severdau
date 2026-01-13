mkdir build & cd build
mkdir solutionx64 & cd solutionx64
cmake -G "Visual Studio 14 2015 Win64" -DCMAKE_INSTALL_PREFIX=../../../../install ../.. -Dprotobuf_BUILD_TESTS=OFF -Dprotobuf_BUILD_SHARED_LIBS=OFF -DCMAKE_GENERATOR_TOOLSET=v140_xp

pause