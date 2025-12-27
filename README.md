This is totally fork from https://github.com/shadow1ng/fscan
Just remain some feature to minimize size, just recon/scan not exp.

# Build
```linux
CGO_ENABLED=1 GOOS=windows GOARCH=amd64 CC=x86_64-w64-mingw32-gcc go build -o mfscan.exe main.go
x86_64-w64-mingw32-strip mfscan.exe
upx -9 mfscan.exe
```