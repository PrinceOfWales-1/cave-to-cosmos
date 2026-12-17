#!/bin/bash
# Git Bash on Windows, with any recent .NET SDK installed.
# bash build.sh app   -> CaveToCosmos.exe
# bash build.sh test  -> test.exe, the simulation without graphics
F=/c/Windows/Microsoft.NET/Framework64/v4.0.30319; FW=$(cygpath -m $F)
R="-nostdlib -noconfig -r:$FW/mscorlib.dll -r:$FW/System.dll -r:$FW/System.Core.dll -r:$FW/System.Drawing.dll -r:$FW/System.Windows.Forms.dll"
ROSLYN=$(cygpath -m "$(ls -d /c/Progra~1/dotnet/sdk/*/Roslyn/bincore/csc.dll | sort -V | tail -1)")
CSC="dotnet $ROSLYN -nologo -langversion:latest -optimize+ -platform:x64 -nowarn:0649,0169,0414,0219,0162,0168"
if [ "$1" = test ]; then $CSC $R -out:test.exe src/Data.cs src/Sim.cs src/People.cs src/War.cs src/Px.cs src/Test.cs 2>&1 | head -40
else $CSC $R -target:winexe -win32icon:src/app.ico -out:${2:-CaveToCosmos.exe} src/Data.cs src/Sim.cs src/People.cs src/War.cs src/Px.cs src/GL.cs src/Show.cs src/Draw*.cs src/Pages.cs src/App.cs 2>&1 | head -40; fi
