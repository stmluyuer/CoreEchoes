from __future__ import annotations

import argparse

from feature_doc_lib import (
    DEFAULT_FEATURE_HTML_PATH,
    DEFAULT_FEATURE_INDEX_PATH,
    DEFAULT_FEATURES_ROOT,
    main_test,
)


parser = argparse.ArgumentParser(description="Validate feature design sources and generated outputs.")
parser.add_argument("--features-root", default=str(DEFAULT_FEATURES_ROOT))
parser.add_argument("--json", default=str(DEFAULT_FEATURE_INDEX_PATH))
parser.add_argument("--html", default=str(DEFAULT_FEATURE_HTML_PATH))
main_test(parser.parse_args())
