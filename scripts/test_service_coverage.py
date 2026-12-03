import tempfile
import unittest
from pathlib import Path

from service_coverage import verify


class CoverageTests(unittest.TestCase):
    def setUp(self):
        directory = tempfile.TemporaryDirectory()
        self.addCleanup(directory.cleanup)
        self.root = Path(directory.name)
        self.services = self.root / 'backend/Kupido.Api/Services'
        self.services.mkdir(parents=True)
        self.service = self.services / 'ListingService.cs'
        self.service.touch()

    def report(self, name, filename, covered):
        report = self.root / name
        lines = ''.join(
            f'<line number="{number}" hits="{int(number in covered)}"/>'
            for number in range(1, 11)
        )
        report.write_text(
            '<coverage><packages><package name="Kupido.Api"><classes>'
            f'<class filename="{filename}"><lines>{lines}</lines></class>'
            '</classes></package></packages></coverage>',
            encoding='utf-8',
        )
        return report

    def test_REQ_NF_03_service_threshold(self):
        passing = self.report('pass.xml', 'Kupido.Api/Services/ListingService.cs', range(1, 8))
        failing = self.report('fail.xml', 'Kupido.Api/Services/ListingService.cs', range(1, 7))
        self.assertTrue(verify(self.root, [passing]))
        self.assertFalse(verify(self.root, [failing]))

    def test_REQ_NF_03_merge_lines_across_reports(self):
        first = self.report('first.xml', '/agent/backend/Kupido.Api/Services/ListingService.cs', range(1, 5))
        second = self.report('second.xml', r'Services\ListingService.cs', range(5, 8))
        self.assertTrue(verify(self.root, [first, second]))

    def test_REQ_NF_03_reject_missing_or_invalid_reports(self):
        self.assertFalse(verify(self.root, []))
        report = self.root / 'invalid.xml'
        report.write_text('<coverage', encoding='utf-8')
        self.assertFalse(verify(self.root, [report]))
        report.write_text('<tests/>', encoding='utf-8')
        self.assertFalse(verify(self.root, [report]))
        report.write_text('<coverage/>', encoding='utf-8')
        self.assertFalse(verify(self.root, [report]))

    def test_REQ_NF_03_reject_missing_service(self):
        (self.services / 'FavoriteService.cs').touch()
        report = self.report('partial.xml', 'Services/ListingService.cs', range(1, 11))
        self.assertFalse(verify(self.root, [report]))

    def test_REQ_NF_03_service_layer_pending_with_valid_report(self):
        self.service.unlink()
        (self.services / 'IListingService.cs').touch()
        (self.services / 'JwtTokenService.cs').touch()
        report = self.report('api.xml', 'Program.cs', range(1, 11))
        self.assertTrue(verify(self.root, [report]))
        self.assertFalse(verify(self.root, []))


if __name__ == '__main__':
    unittest.main()
