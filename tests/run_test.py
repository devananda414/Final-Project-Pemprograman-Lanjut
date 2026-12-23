import os, shutil, subprocess, sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
PROJ = os.path.join(ROOT, 'FinalProject')
WORK = os.path.join(os.environ.get('TEMP', r'C:\Users\RAZZ\AppData\Local\Temp'), 'opencode', 'test_repo')
CSC = r'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
DOTNET = r'C:\Program Files\dotnet\dotnet.exe'

# Build aplikasi dulu supaya System.Data.SQLite.dll + interop tersedia di bin\Debug
r = subprocess.run([DOTNET, 'msbuild', os.path.join(PROJ, 'FinalProject.csproj'),
                    '/p:Configuration=Debug', '/v:minimal', '/nologo'],
                   capture_output=True, text=True, timeout=300)
print('build aplikasi rc', r.returncode)
if r.returncode != 0:
    print(r.stdout[-1500:], r.stderr[-1500:])
    sys.exit(1)

# Siapkan folder kerja isolasi: source + dll aplikasi, DB dimulai dari nol
if os.path.isdir(WORK):
    shutil.rmtree(WORK)
os.makedirs(os.path.join(WORK, 'bin'))
for f in ['ParkirDb.cs', 'Models.cs', 'Controllers.cs']:
    shutil.copy2(os.path.join(PROJ, f), os.path.join(WORK, f))
shutil.copy2(os.path.join(ROOT, 'tests', 'TestParkir.cs'), os.path.join(WORK, 'TestParkir.cs'))

debug = os.path.join(PROJ, 'bin', 'Debug')
shutil.copy2(os.path.join(debug, 'System.Data.SQLite.dll'), os.path.join(WORK, 'bin', 'System.Data.SQLite.dll'))
for d in ['x64', 'x86']:
    shutil.copytree(os.path.join(debug, d), os.path.join(WORK, 'bin', d))

args = [CSC, '/nologo', '/target:exe', '/out:bin\\TestParkir.exe',
        '/r:bin\\System.Data.SQLite.dll',
        '/r:System.Data.dll', '/r:System.Windows.Forms.dll', '/r:System.Drawing.dll',
        '/r:System.Core.dll', '/r:Microsoft.CSharp.dll',
        'ParkirDb.cs', 'Models.cs', 'Controllers.cs', 'TestParkir.cs']
r = subprocess.run(args, cwd=WORK, capture_output=True, text=True)
print('compile test rc', r.returncode)
if r.returncode != 0:
    print(r.stdout, r.stderr)
    sys.exit(1)

r2 = subprocess.run([os.path.join(WORK, 'bin', 'TestParkir.exe')], cwd=os.path.join(WORK, 'bin'), capture_output=True, text=True)
print(r2.stdout)
if r2.stderr:
    print(r2.stderr)
sys.exit(r2.returncode)
