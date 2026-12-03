"""REQ-NF-03: check executable line coverage for Kupido's business services."""

import argparse
import sys
import xml.etree.ElementTree as ET
from pathlib import Path, PurePosixPath


def service_path(filename):
    parts = PurePosixPath(filename.replace('\\', '/')).parts
    if parts[:1] == ('Services',):
        return '/'.join(parts)
    if 'Kupido.Api' in parts:
        relative = parts[parts.index('Kupido.Api') + 1:]
        if relative[:1] == ('Services',):
            return '/'.join(relative)
    return None


def service_lines(reports, services):
    lines = {}
    for report in reports:
        coverage = ET.parse(report).getroot()
        if coverage.tag != 'coverage' or coverage.find('./packages/package/classes/class/lines/line') is None:
            raise ValueError(f'{report} contains no Cobertura line data')
        for cs_class in coverage.findall('./packages/package[@name="Kupido.Api"]/classes/class'):
            filename = service_path(cs_class.attrib['filename'])
            if filename not in services:
                continue
            for line in cs_class.findall('./lines/line'):
                number = int(line.attrib['number'])
                hits = int(line.attrib['hits'])
                if number <= 0 or hits < 0:
                    raise ValueError(f'invalid coverage line in {report}')
                key = (filename, number)
                lines[key] = max(lines.get(key, 0), hits)
    return lines


def verify(root, reports):
    if not reports:
        print('REQ-NF-03: no Cobertura reports found.')
        return False

    api = root / 'backend/Kupido.Api'
    # Interfaces use the I + PascalCase convention in AGENTS.md.
    services = {
        file.relative_to(api).as_posix()
        for file in (api / 'Services').rglob('*.cs')
        if not (file.stem.startswith('I') and file.stem[1:2].isupper())
        and file.name != 'JwtTokenService.cs'
    }
    try:
        lines = service_lines(reports, services)
    except (ET.ParseError, OSError, KeyError, ValueError) as error:
        print(f'REQ-NF-03: cannot evaluate Cobertura: {error}')
        return False

    if not services:
        print('REQ-NF-03: pending acceptance (no business service implementation).')
        return True

    missing = services - {filename for filename, _ in lines}
    if missing:
        print('REQ-NF-03: missing executable lines for ' + ', '.join(sorted(missing)))
        return False

    covered = sum(hits > 0 for hits in lines.values())
    print(f'REQ-NF-03: {covered}/{len(lines)} service lines ({covered / len(lines):.2%}), required 70%.')
    return covered * 100 >= 70 * len(lines)


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('results', type=Path, help='directory containing Coverlet reports')
    args = parser.parse_args()
    root = Path(__file__).resolve().parents[1]
    sys.exit(0 if verify(root, sorted(args.results.rglob('coverage.cobertura.xml'))) else 1)
