"""Run Propositions and Serializables policy fixtures with Odin in a temporary project."""
from pathlib import Path
import sys
import argparse
import json
import shutil
import subprocess
import time


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--workdir', required=True, type=Path)
    parser.add_argument('--odin', required=True, type=Path, help='Existing Sirenix folder to copy')
    parser.add_argument('--unity', required=True, type=Path)
    parser.add_argument('--utils', required=True, type=Path, help='Local Utils/Core package')
    parser.add_argument('--serializables', required=True, type=Path)
    parser.add_argument('--player', action='store_true')
    parser.add_argument('--tooling', type=Path, required=True, help='Verified pinned UPM checkout or bundle')
    args = parser.parse_args()
    sys.path.insert(0, str(args.tooling.resolve() / 'tools'))
    from riseon.unity_process import run_unity
    output = args.workdir.resolve()
    if not output.is_relative_to(Path('D:/Temp').resolve()):
        parser.error('--workdir must be under D:/Temp')
    repo = Path(__file__).resolve().parents[1]
    snapshot = output / 'Candidate'
    project = output / 'UnityTest'
    shutil.copytree(repo, snapshot, ignore=shutil.ignore_patterns('.git', 'tools', '.riseon-cache', '.riseon-state'), dirs_exist_ok=True)
    for filename, folder in [('PolicyTarget.cs', 'Runtime'), ('PropositionPolicyProbe.cs', 'Editor')]:
        shutil.copy2(repo / 'tools/fixtures~' / filename, snapshot / folder / filename)
    # The fixture runs inside the copied Editor assembly to inspect internal tree state.
    asmdef = snapshot / 'Editor/RiseOn.Propositions.Editor.asmdef'
    assembly = json.loads(asmdef.read_bytes())
    assembly['references'].append('RiseOn.Utils.Editor')
    asmdef.write_bytes(json.dumps(assembly, indent=4).encode())
    assets = project / 'Assets'
    (assets / 'Editor').mkdir(parents=True, exist_ok=True)
    shutil.copy2(repo / 'tools/fixtures~/TransientPickerFixture.cs', assets / 'Editor/TransientPickerFixture.cs')
    settings = project / 'ProjectSettings'
    packages = project / 'Packages'
    for folder in (assets, settings, packages):
        folder.mkdir(parents=True, exist_ok=True)
    shutil.copytree(args.odin, assets / 'Plugins/Sirenix', dirs_exist_ok=True)
    shutil.copy2(repo / 'tools/fixtures~/PolicyConsumer.cs', assets / 'PolicyConsumer.cs')
    if not (settings / 'ProjectSettings.asset').exists():
        (settings / 'ProjectSettings.asset').write_bytes(b"%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n--- !u!129 &1\nPlayerSettings:\n  m_ObjectHideFlags: 0\n  serializedVersion: 28\n  companyName: RiseOn\n  productName: Proposition Policy Probe\n  scriptingDefineSymbols:\n    Android: ODIN_INSPECTOR\n    Standalone: ODIN_INSPECTOR\n    iPhone: ODIN_INSPECTOR\n")
    (settings / 'ProjectVersion.txt').write_bytes(b'm_EditorVersion: 6000.3.19f1\n')
    manifest = {'dependencies': {
        'com.riseon.propositions': 'file:' + snapshot.as_posix(),
        'com.riseon.serializables': 'file:' + args.serializables.resolve().as_posix(),
        'com.riseon.utils': 'file:' + args.utils.resolve().as_posix(),
        'com.unity.modules.imgui': '1.0.0',
        'com.unity.modules.uielements': '1.0.0',
        'com.unity.nuget.newtonsoft-json': '3.2.1',
        'com.unity.mathematics': '1.3.2',
    }}
    (packages / 'manifest.json').write_bytes(json.dumps(manifest, indent=2).encode())
    methods = ['Run', 'RunPicker', 'CompilePlayers'] if args.player else ['Run', 'RunPicker']
    for method in methods:
        command = [str(args.unity), '-batchmode', '-nographics', '-quit', '-projectPath', str(project),
                   '-logFile', str(output / (method + '.log')), '-executeMethod',
                   'RiseOn.Propositions.Editor.PropositionPolicyProbe.' + method]
        started = time.monotonic()
        try:
            flags = command[1:]
            index = flags.index('-logFile'); log = Path(flags[index + 1]); del flags[index:index + 2]
            code = run_unity(args.unity, flags, log, 300, cwd=project)
            receipt = {'command': command, 'exit': code, 'seconds': round(time.monotonic() - started, 2)}
        except subprocess.TimeoutExpired:
            receipt = {'command': command, 'timeout': 300}
        (output / (method + '-command.json')).write_bytes(json.dumps(receipt, indent=2).encode())
        print(json.dumps(receipt), flush=True)
        if receipt.get('exit', 1) != 0:
            return receipt.get('exit', 1)
    return 0


if __name__ == '__main__':
    raise SystemExit(main())
