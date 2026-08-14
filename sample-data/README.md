# Sample Data

This folder contains sample uploaded documents that are referenced in the database export.

## Contents

- **uploads/** — Document files referenced by the `asset_documents` table

## How to Use

After importing the database, copy the uploads folder to the API working directory:

### Option 1: Copy to API project

```bash
cp -r sample-data/uploads/ src/AssetMS.API/uploads/
```

### Option 2: Configure a different path

Edit `appsettings.Development.json`:

```json
"FileStorage": {
  "LocalPath": "/absolute/path/to/sample-data/uploads"
}
```

## Included Files

| File | Type | Size | Referenced By |
|------|------|------|---------------|
| 11d60080-5db1-4fc5-97b7-6b173f1a5f41.pdf | PDF | 998 KB | Asset documents |
| 7666c72d-8023-48d8-ae70-71f187920f1b.pdf | PDF | 304 KB | Asset documents |
| a1639a63-a2a7-4e0a-a47f-29752d1b52e5.pdf | PDF | 998 KB | Asset documents |
| b351097a-abab-421a-9f70-5b25f53da212.pdf | PDF | 549 KB | Asset documents |
| ce586b3a-4745-4fd9-ac71-9413d9925d4e.jpg | JPG | 46 KB | Asset documents |

All files are properly registered in the `asset_documents` table with metadata (original filename, upload date, file size, MIME type).

## Notes

- Files use UUID-based names to prevent conflicts and path traversal attacks
- Original filenames and metadata are stored in the database
- Document access is controlled by the API authentication layer
- Maximum file size: 20 MB
- Allowed types: PDF, JPG, JPEG, PNG, DOC, DOCX, XLS, XLSX
