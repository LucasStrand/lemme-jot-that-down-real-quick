# Jotit for Windows

This optional PowerToys Run plugin sends #text to the README on the eureka branch of a GitHub repository. The repository and branch must already exist. It is separate from Clippit. Enable just one plugin for these prefixes.

Run ./build.ps1 -Repository OWNER/REPO -Account USERNAME in PowerShell with NASM, MinGW and .NET 10 installed. The build runs an offline self-test and uses the named GitHub CLI account in Windows Credential Manager at runtime. The binary contains the selected destination and account name. Do not distribute a personal build.

Add -Install to install, then restart PowerToys. In PowerToys Run settings enable global results, assign ! to this plugin, and manually change Services to !svc and Value Generator to ##. The plugin also handles !g, !ai, !ant, !xai and !alphabet. No URL protocol is needed.
