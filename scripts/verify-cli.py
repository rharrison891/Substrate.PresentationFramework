import subprocess,json,hashlib,pathlib,os,tempfile,shutil
root=pathlib.Path(__file__).resolve().parent.parent
env=os.environ.copy()
host=shutil.which('dotnet')
if not host: raise RuntimeError('Install the .NET 10 SDK and put dotnet on PATH first.')
cli=[host,str(root/'Substrate.Tools.Console/bin/Debug/net10.0/Substrate.Tools.Console.dll')]
if not pathlib.Path(cli[1]).is_file(): raise RuntimeError('Run dotnet build Substrate.sln -m:1 first (Debug configuration).')
def run(*args):return subprocess.run(cli+list(args),cwd=root,env=env,capture_output=True,text=True,timeout=90)
def snapshot():
    # Skip build products and Visual Studio's exclusively locked indexes.
    files = {}
    for path, dirs, names in os.walk(root):
        dirs[:] = [d for d in dirs if d not in {'bin', 'obj', '.git', '.vs', 'artifacts', 'Packages'}]
        for name in names:
            if name.endswith('.lock'):
                continue
            p = pathlib.Path(path, name)
            files[str(p.relative_to(root))] = hashlib.sha256(p.read_bytes()).hexdigest()
    return files
before=snapshot()
p=run('inspect','System.Windows.Controls.TextBox');assert p.returncode==0,p.stderr
x=json.loads(p.stdout);assert any(v['Name']=='Foreground' for v in x['Control']['Properties']);assert any(v['Name']=='HoverForeground' for v in x['ApplicableRules'])
print('PASS inspect includes inherited members and applicable rules')
p=run('preview');assert p.returncode==0,p.stderr;assert snapshot()==before
print('PASS preview leaves every source/resource/configuration file unchanged')
conf=json.loads((root/'generation.json').read_text());conf['Rules'][0]['DefaultValue']='not valid C# @'
with tempfile.TemporaryDirectory(prefix='substrate-cli-') as d:
 invalid=pathlib.Path(d)/'invalid.json';invalid.write_text(json.dumps(conf));p=run('generate','--config',str(invalid));assert p.returncode==1,(p.returncode,p.stderr);assert snapshot()==before
print('PASS invalid generation exits 1 and preserves all existing files')
p=run('generate');assert p.returncode==0,p.stderr;assert snapshot()==before
print('PASS repeated validated generation preserves bytes of all generated and handwritten files')
p=run('unknown');assert p.returncode==2
print('PASS invalid command exits 2')
