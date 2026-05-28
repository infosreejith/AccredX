#!/bin/bash
# AccredX — codesign-wrapper.sh
#
# Strips macOS extended-attribute "detritus" (com.apple.FinderInfo,
# com.apple.fileprovider.fpfs#P, com.apple.provenance, etc.) from every
# path argument IMMEDIATELY before handing control to the real codesign.
#
# This eliminates the "resource fork, Finder information, or similar
# detritus not allowed" error that DevExpress NuGet packages cause on
# macOS because Finder re-decorates directories after our pre-build strip.
#
# Configured in DxApplication.csproj via CodesignExe / CodesignPath.

for arg in "$@"; do
    # Strip from any argument that looks like an existing filesystem path
    if [[ ! "$arg" =~ ^- ]] && [ -e "$arg" ]; then
        /usr/bin/xattr -cr "$arg" 2>/dev/null || true
    fi
done

exec /usr/bin/codesign "$@"
