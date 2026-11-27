# Augmentation Export Worker Deployment

## Boundary

The Astro site remains static. Personal recipes and generated study snapshots stay in the visitor's IndexedDB. Document generation is the only server operation: the browser sends a compact versioned recipe, and the worker reloads the canonical augmentation bank, recomputes the result, invokes QAGeneratorLib, and converts DOCX files with LibreOffice.

Do not run LibreOffice in a Netlify Function. Route `/api/augmentation/*` through a same-origin reverse proxy to the long-running ASP.NET Core worker, or configure the worker's exact CORS origin and set `PUBLIC_AUGMENTATION_EXPORT_API` to its HTTPS URL.

## DigitalOcean server access

The augmentation worker runs on the DigitalOcean Droplet at `138.197.190.74`. From the project owner's Windows development computer, a trusted SSH connection as `root` was successfully used on 2026-11-27:

```powershell
ssh -o BatchMode=yes -o StrictHostKeyChecking=yes root@138.197.190.74 'systemctl is-active rissor-augmentation.service'
```

The expected response is `active`. For an interactive session, use `ssh root@138.197.190.74`. This records a connection that worked on that computer; it does not guarantee the same credentials or host-key configuration will exist in another environment. An agent running in a restricted sandbox may need network/filesystem access approval to use the existing SSH configuration.

Use the IP address above for the known connection: on the verification date, strict host-key checking did not recognize `augmentation.risaletedris.com` as a known SSH host, even though it resolved to the same server. If verification fails, confirm the server identity and host key through a trusted channel before changing SSH trust settings; do not disable host-key checking. Do not put private keys, passwords, or tokens in the repository.

The production systemd service is `rissor-augmentation.service`, running as user `rissor`; its existing worker directory is `/opt/rissor/augmentation-worker` and its assets directory is `/opt/rissor/assets`. The public readiness endpoint is `https://augmentation.risaletedris.com/health/ready`. These are operational details observed on the verification date and should be checked again before a deployment.

If SSH is unavailable, sign in to DigitalOcean, open the Droplet from the Droplets list, and select **Web Console**. The console is a fallback for inspecting and managing the server; it does not require creating another SSH key for the connection documented above.

## Runtime prerequisites

- .NET 9 runtime/SDK
- Repository-local `QAGeneratorLib` NuGet package available at build time
- LibreOffice and the fonts used by the documents
- Read-only access to the exact `assets/augmentation-catalog.json` and augmentation-bank revision deployed with the site
- A writable, ephemeral job directory

The default build restores `packages/QAGeneratorLib.4.1.14-rissor-hints.2.nupkg` through the root `NuGet.config`; no QAGeneratorSolution source checkout is required. Set `QAGENERATOR_LIB_PROJECT` (or the MSBuild property `QAGeneratorLibProject`) only to override the package while developing QAGeneratorLib itself. Set `SOFFICE_PATH` when LibreOffice is not on `PATH`.

## Configuration

ASP.NET Core environment-variable names use double underscores:

```text
Augmentation__AssetsRoot=/srv/rissor/assets
Augmentation__JobRoot=/srv/rissor/jobs
Augmentation__SofficePath=/usr/bin/soffice
Augmentation__AnswerHintMode=LegacyPrefix
Augmentation__AllowedOrigins__0=https://example.org
```

`LegacyPrefix` is the code default. The separately approved production release on 2026-11-27 sets `Augmentation__AnswerHintMode=SelectedWords`. Books covered by the overlay use selected-word hints; a missing or invalid selection within such a book is completely masked. Books outside the overlay retain the legacy prefix behavior. Coverage is carried with each question through redistribution, so a combined export can contain both behaviors. Test subsequent releases in a canary with their matching catalog and bank before changing production.

The active worker release is `/opt/rissor/releases/answer-hints-568e9c73`, selected by `/etc/systemd/system/rissor-augmentation.service.d/zz-answer-hints.conf`. Its catalog revision is `568e9c73ac9da8de3357c1177b091ff3cc42a5550edaf93a2515762b2a0f0194`; the matching Netlify deployment is `6b09259020a05ce11aa29809`. This release covers Tabiat Risalesi and 11. Söz; other books retain legacy hints. The previous worker and assets remain in their original directories, with a verified archive at `/opt/rissor/hint-canary-e82a200a/production-backup.tar.gz` and its service-file backup alongside it. For rollback, remove only the new override, reload systemd and restart the worker, and restore the previous Netlify deployment `6b075ad322ada71457d3e8d3` so the site and worker catalogs match.

## Answer-hint overlay preparation

Use only reviewed, reconciled hint selections. `hazirlayici/tools/answer_hint_overlay.py` reads `input-snapshots.jsonl`, `reconciled-results.json`, and one or more matching Rissor part/grade source JSON files. Pass each source with `--source` and a new output path with `--output`. The command refuses to overwrite an existing output. It checks source question identity and answer equality and stores the source revision and normalized answer hash. Reconciled results do not retain original model-response ordering, so historical random drops cannot always be independently reconstructed from the recorded sorted numbers.

Import the resulting manifest with `npm run augmentation:import -- --overlay <manifest.json>`. Every manifest entry must match exactly one source question and pass revision, answer hash, order, range and 33-percent checks. The importer validates all entries before publishing, writes revision-named source files, and publishes the catalog last. Deploy the resulting catalog and all referenced sources together to the site and worker; retain the previous release for rollback. The producer declares covered books in `coveredBookSlugs`; all of their parts and grades use selected-word mode, including fully masked missing entries. Books outside that list use legacy hints. For older manifests without the list, coverage is inferred from the books present in their entries. A changed answer or dependency revision requires a new reviewed overlay.

The first release uses an in-memory bounded queue and status registry. Run one worker replica with a private job root. Startup removes orphaned directories because their in-memory job tokens cannot be recovered. Horizontal scaling requires replacing both queue/status storage and artifact storage with shared durable services; merely adding replicas would make polling nondeterministic.

## Endpoints and operations

- `GET /health/live`: process liveness
- `GET /health/ready`: catalog and LibreOffice readiness
- `POST /api/augmentation/exports`: validate and enqueue a recipe; fixed-window limit is five creates per minute per ASP.NET partition
- `GET /api/augmentation/exports/{token}`: poll state
- `DELETE /api/augmentation/exports/{token}`: cancel queued/running work
- `GET /api/augmentation/exports/{token}/artifacts/{name}`: download a ready artifact

Terminate TLS at the proxy. Keep the worker private when using a same-origin proxy. Preserve request-size limits at the proxy, add an IP-aware outer rate limit, and do not log request bodies because titles may be personal. Worker logs contain job IDs and failures, not questions or answers.

Ready artifacts expire after one hour. Failed job metadata expires after fifteen minutes. Cancellation deletes partial files, periodic cleanup removes expired files, and startup removes files left by a terminated process.

## Release gate

1. Run `npm run augmentation:import` and deploy the resulting catalog/bank.
2. Run both .NET test harnesses.
3. Start the worker and verify `/health/ready`.
4. Submit a two-part, one-grade pilot; require six downloadable artifacts.
5. Validate DOCX ZIP structure and the `%PDF-` headers; inspect page layout on the target LibreOffice image.
6. Set the static site's `PUBLIC_AUGMENTATION_EXPORT_API`.
7. Enable `PUBLIC_AUGMENTATION_ENABLED=true` only after the worker and static catalog revisions match.

Pin the LibreOffice container/VM image and fonts for repeatable layout. PDF byte equality across operating systems is not a valid release assertion; use structural checks plus a representative visual/page-layout pilot.
