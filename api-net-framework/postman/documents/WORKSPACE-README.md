# Local View workspace — Appraisal Portal API

This folder uses Postman's **Native Git / Local View** layout (collection schema 3.0).
The workspace binding lives in `../../.postman/resources.yaml` and points at a local
workspace id; no cloud login is required to edit or run the files.

## What "Local View" means here

- The files in `postman/` are the source of truth. Git diffs are readable.
- Each request is a `*.request.yaml` file.
- Each request may have a sibling `<request-stem>.resources/` directory containing
  saved examples (`examples/*.example.yaml`); future resource types can live there too.
- Folder and collection metadata lives in `.resources/definition.yaml`.
- The Postman desktop app opens the same files through **Local View**; the web app
  cannot edit Local View.

## Directory rules

```text
postman/
├── collections/
│   └── Appraisal Portal API/
│       ├── .resources/definition.yaml      # collection name, description, variables, scripts
│       ├── Auth/
│       │   ├── .resources/definition.yaml  # folder name, description, order
│       │   ├── 01 login-junior-jr-pass123.request.yaml
│       │   └── 01 login-junior-jr-pass123.resources/examples/default.example.yaml
│       └── ...
├── environments/*.environment.yaml
├── globals/*.globals.yaml
├── flows/*.flow
├── documents/*.md
├── specs/*.swagger.json
└── data/*.csv|*.json|*.txt     # *.txt = multipart upload sample
```

### Naming

- Request files use a short numeric stem (`33 contributions-create-expect-201.request.yaml`);
  the display `name:` inside the YAML keeps the long human-readable title.
- Resource folders must stay ≤64 characters and avoid characters that are unsafe on
  Windows/macOS (for example `,`). Postman lint reports these as `FMT019` / `FMT201`.
- Keep one request per file, one folder per file; do not flatten the folders — the
  run order depends on `order:` values.

### Ordering

`order:` is a numeric index inside the parent folder. The current order is:

| Folder | Order | Requests |
| --- | --- | --- |
| Auth | 1000 | 01–05 |
| Security and Errors | 2000 | 06–18 |
| Caching CORS and Versioning | 3000 | 19–28, 28a–28b |
| Contributions | 4000 | 29–39 |
| Files | 4500 | 47–49 |
| Reviews | 5000 | 40–42 |
| Docs | 6000 | 43–45 |
| Data Driven | 7000 | 46 |

## Script types

Collection-level scripts use the protocol-prefixed lifecycle name:

```yaml
scripts:
  - type: http:beforeRequest
    language: text/javascript
    code: |-
      // ...
```

Request-level scripts use `beforeRequest` / `afterResponse`:

```yaml
scripts:
  - type: afterResponse
    language: text/javascript
    code: |-
      pm.test('ok', () => pm.response.to.have.status(200));
```

Using `beforeRequest` at collection scope makes the collection fail to load with
`Invalid input for model "Collection"` and `EISDIR`. This is the one format gotcha
worth remembering.

## Editing workflow

1. Edit the YAML files.
2. Lint:
   ```bash
   postman collection lint "api-net-framework/postman/collections/Appraisal Portal API"
   ```
3. Run an in-order smoke test against a running API:
   ```bash
   postman collection run "api-net-framework/postman/collections/Appraisal Portal API" \
     --environment "api-net-framework/postman/environments/Appraisal Portal - Local.environment.yaml"
   ```
   Run from the repository root; the upload request's relative `src`
   (`api-net-framework/postman/data/sample-evidence.txt`) is resolved from the working directory.
4. If you need the portable single-file export, update
   `postman/AppraisalPortal.postman_collection.json` to match. The two formats carry
   the same requests, scripts and descriptions; the JSON copy does not embed saved
   examples.

## Adding a request

1. Create `<folder>/<NN short-slug>.request.yaml` with `$kind: http-request`,
   `name`, `method`, `url`, `order`, optional `headers` / `body`, `description`,
   `scripts`.
2. Create `<folder>/<NN short-slug>.resources/examples/default.example.yaml` with
   `$kind: http-example`, `request`, and a `response` (`statusCode`, `statusText`,
   `headers`, `body`).
3. Add the matching item to the JSON collection.
4. Lint and run.

## Adding an environment

1. Copy `environments/Appraisal Portal - Local.environment.yaml`.
2. Rename the file and the `name:` field.
3. Keep the same keys; only values change (for example a deployed `baseUrl`).
4. Never commit real tokens or secrets — the runner writes tokens at run time.

## Data-driven runs

Use a plain CSV or JSON iteration file, which is available on the free plan:

```bash
postman collection run "api-net-framework/postman/collections/Appraisal Portal API" \
  --environment "api-net-framework/postman/environments/Appraisal Portal - Local.environment.yaml" \
  -d api-net-framework/postman/data/contributions.csv
```

Postman **Datasets** are a paid feature; this workspace intentionally does not ship a
`.dataset.yaml`.

## Adding a flow

The workspace already ships `flows/Appraisal Portal Smoke Flow.flow`, a request
chain that logs in as three roles, creates and updates a contribution, checks the
Junior delete is `403`, then deletes as Team Lead. Open it in the desktop app under
**Flows → Local View → Open Flow**, pick the **Appraisal Portal - Local**
environment and press **Run**. See `../flows/README.md` for the block table.

To create another flow use **Flows → Local View → New flow**. The CLI can create
the scaffold (`postman flows create --name "<name>"`) but the visual graph is edited
in the app. Keep the `.flow` file in `postman/flows/`. Request blocks should point at
collection files with a workspace-relative `config.element.path` (for example
`postman/collections/Appraisal Portal API/Auth/01 login-junior-jr-pass123.request.yaml`);
the app resolves it to local IDs on open and rewrites it on save.

## Related docs

- `../README.md` — inventory and run commands.
- `API-Guide.md` — endpoint/auth/versioning reference.
- `Test-Runbook.md` — presenter script for the smoke demo.
