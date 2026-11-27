import assert from "node:assert/strict";
import { mkdir, mkdtemp, readFile, rm, writeFile } from "node:fs/promises";
import { tmpdir } from "node:os";
import { join } from "node:path";
import test from "node:test";
import {
  buildAugmentationCatalog,
  buildAugmentationSource,
  importAugmentationBank,
  parseJsonDocument,
  parseDependencyPayload,
  writeJsonIfChanged
} from "./augmentation-bank.mjs";

test("JSON input accepts a UTF-8 BOM from legacy library manifests", () => {
  assert.deepEqual(parseJsonDocument("\uFEFF{\"schemaVersion\":1}"), { schemaVersion: 1 });
});

const questionText = `
Sample title
Set - 1
1. S: Parent?
C: Parent answer. (2 words)
2. S: Child?
C: Child answer. (2 words)
Set - 2
1. S: Other?
C: Other answer. (2 words)
`;

const dependencyPayload = {
  schema_version: 1,
  sets: [
    {
      set_number: 1,
      direct_dependencies: [
        {
          question_id: "S1Q2",
          depends_on: [{ question_id: "S1Q1", dependency_type: "question_reference" }]
        }
      ]
    }
  ]
};

test("dependency payloads become direct source-id mappings", () => {
  assert.deepEqual(parseDependencyPayload(dependencyPayload), new Map([
    ["S1Q2", ["S1Q1"]]
  ]));
});

test("full augmentation sources preserve every printed question and namespace identities", () => {
  const source = buildAugmentationSource({
    bookSlug: "sample-book",
    bookTitle: "Sample Book",
    gradeSlug: "5-sinif",
    partNo: "p08",
    partNumber: 8,
    title: "Sample Part",
    sourcePath: "source/SveC_5sinif_sample-book-p08-title.txt",
    questionText,
    dependencyPayload
  });

  assert.equal(source.schemaVersion, 1);
  assert.equal(source.setCount, 2);
  assert.equal(source.questionCount, 3);
  assert.match(source.sourceRevision, /^[a-f0-9]{64}$/);
  assert.deepEqual(source.sets[0].questions[1], {
    canonicalId: "sample-book:p08:5-sinif:S1Q2",
    sourceQuestionId: "S1Q2",
    sourceSetNumber: 1,
    sourceQuestionNumber: 2,
    question: "Child?",
    answer: "Child answer.",
    wordCount: 2,
    hint: "",
    dependsOn: ["sample-book:p08:5-sinif:S1Q1"]
  });
});

test("augmentation catalog is compact, ordered, and exposes lazy grade URLs", () => {
  const sourceP08 = buildAugmentationSource({
    bookSlug: "sample-book",
    bookTitle: "Sample Book",
    gradeSlug: "5-sinif",
    partNo: "p08",
    partNumber: 8,
    title: "Part Eight",
    sourcePath: "source/SveC_5sinif_sample-book-p08-first-second-third-fourth-fifth-sixth.txt",
    questionText
  });
  const sourceP07 = buildAugmentationSource({
    bookSlug: "sample-book",
    bookTitle: "Sample Book",
    gradeSlug: "8-sinif",
    partNo: "p07",
    partNumber: 7,
    title: "Part Seven",
    sourcePath: "source/SveC_8sinif_sample-book-p07-alpha-beta-gamma-delta-epsilon-zeta.txt",
    questionText
  });

  const catalog = buildAugmentationCatalog([sourceP08, sourceP07]);
  assert.equal(catalog.books.length, 1);
  assert.deepEqual(catalog.books[0].parts.map((part) => part.partNo), ["p07", "p08"]);
  assert.deepEqual(
    catalog.books[0].parts.map((part) => part.labelSlug),
    [
      "alpha-beta-gamma-delta-epsilon-zeta",
      "first-second-third-fourth-fifth-sixth"
    ]
  );
  assert.deepEqual(
    catalog.books[0].parts.map((part) => part.textUrl),
    [
      "/assets/sample-book/parcalar/sample-book-p07-alpha-beta-gamma-delta-epsilon-zeta.txt",
      "/assets/sample-book/parcalar/sample-book-p08-first-second-third-fourth-fifth-sixth.txt"
    ]
  );
  assert.deepEqual(Object.keys(catalog.books[0].parts[0].grades), ["8-sinif"]);
  assert.equal(
    catalog.books[0].parts[0].grades["8-sinif"].url,
    "/assets/sample-book/augmentation-bank/8-sinif/p07.json"
  );
  assert.match(catalog.catalogRevision, /^[a-f0-9]{64}$/);
});

test("JSON writer avoids touching unchanged generated data", async () => {
  const root = await mkdtemp(join(tmpdir(), "rissor-augmentation-bank-"));
  try {
    const path = join(root, "nested", "source.json");
    assert.equal(await writeJsonIfChanged(path, { value: 1 }), true);
    const before = await readFile(path, "utf8");
    assert.equal(await writeJsonIfChanged(path, { value: 1 }), false);
    assert.equal(await readFile(path, "utf8"), before);
    await writeFile(path, "{}\n", "utf8");
    assert.equal(await writeJsonIfChanged(path, { value: 1 }), true);
  } finally {
    await rm(root, { recursive: true, force: true });
  }
});
import { createHash } from "node:crypto";
import { applyAnswerHintOverlay } from "./augmentation-bank.mjs";

const source = () => ({ key: "book:5-sinif:p01", bookSlug: "book", gradeSlug: "5-sinif", partNo: "p01", partNumber: 1, sourceRevision: "rev", sets: [{ questions: [{ canonicalId: "book:p01:5-sinif:S1Q1", answer: "one two three four five six", hint: "original" }] }] });
const entry = (s) => ({ bookSlug: s.bookSlug, sourcePartKey: "book:p01", gradeSlug: s.gradeSlug, canonicalId: s.sets[0].questions[0].canonicalId, sourceRevision: s.sourceRevision, answerSha256: createHash("sha256").update(s.sets[0].questions[0].answer).digest("hex"), selectedWordNumbers: [2] });

test("overlay validates identity and preserves an explicit empty selection without mutating inputs", () => {
  const s = source(); const e = entry(s); e.selectedWordNumbers = [];
  const [result] = applyAnswerHintOverlay([s], { schemaVersion: 1, entries: [e] });
  assert.deepEqual(result.sets[0].questions[0].selectedHintWordNumbers, []);
  assert.equal(result.hintOverlayCovered, true);
  assert.equal(result.sets[0].questions[0].hint, "original");
  assert.equal(s.sets[0].questions[0].selectedHintWordNumbers, undefined);
});

test("overlay coverage is book-wide and distinct from missing question selections", () => {
  const covered = source();
  const missingPart = { ...source(), key: "book:5-sinif:p02", partNo: "p02", sets: [{ questions: [{ canonicalId: "book:p02:5-sinif:S1Q1", answer: "one two three four" }] }] };
  const uncovered = { ...source(), key: "other:5-sinif:p01", bookSlug: "other" };
  const result = applyAnswerHintOverlay([covered, missingPart, uncovered], { schemaVersion: 1, entries: [entry(covered)] });
  assert.equal(result[0].hintOverlayCovered, true);
  assert.equal(result[1].hintOverlayCovered, true);
  assert.equal(result[1].sets[0].questions[0].selectedHintWordNumbers, undefined);
  assert.equal(result[2].hintOverlayCovered, false);
  assert.equal(buildAugmentationCatalog(result).books.find(b => b.slug === "book").parts[0].grades["5-sinif"].hintOverlayCovered, true);
});

test("explicit book coverage remains fail-closed even when every selection is missing", () => {
  const s = source();
  const [result] = applyAnswerHintOverlay([s], { schemaVersion: 1, coveredBookSlugs: ["book"], entries: [] });
  assert.equal(result.hintOverlayCovered, true);
  assert.equal(result.sets[0].questions[0].selectedHintWordNumbers, undefined);
  assert.throws(() => applyAnswerHintOverlay([s], { schemaVersion: 1, coveredBookSlugs: [], entries: [entry(s)] }));
  assert.throws(() => applyAnswerHintOverlay([s], { schemaVersion: 1, coveredBookSlugs: ["book", "book"], entries: [] }));
});

test("overlay rejects stale, ambiguous, malformed or unsafe entries", () => {
  const s = source(); const e = entry(s);
  for (const bad of [
    { ...e, sourcePartKey: "other:p01" }, { ...e, gradeSlug: "8-sinif" },
    { ...e, canonicalId: "missing" }, { ...e, sourceRevision: "stale" },
    { ...e, answerSha256: "0".repeat(64) }, { ...e, selectedWordNumbers: [2, 2] },
    { ...e, selectedWordNumbers: [3, 2] }, { ...e, selectedWordNumbers: [7] },
    { ...e, selectedWordNumbers: [1, 2] }, { ...e, selectedWordNumbers: null }
  ]) assert.throws(() => applyAnswerHintOverlay([s], { schemaVersion: 1, entries: [bad] }));
  assert.throws(() => applyAnswerHintOverlay([s, s], { schemaVersion: 1, entries: [e] }));
  assert.throws(() => applyAnswerHintOverlay([s], { schemaVersion: 1, entries: [e, e] }));
  assert.throws(() => applyAnswerHintOverlay([s], { schemaVersion: 2, entries: [] }));
});

test("catalog revision changes when selection changes without changing source revision", () => {
  const s = source(); const e = entry(s);
  const selected = applyAnswerHintOverlay([s], { schemaVersion: 1, entries: [e] });
  const empty = applyAnswerHintOverlay([s], { schemaVersion: 1, entries: [{ ...e, selectedWordNumbers: [] }] });
  assert.notEqual(buildAugmentationCatalog(selected).catalogRevision, buildAugmentationCatalog(empty).catalogRevision);
  assert.equal(selected[0].sourceRevision, s.sourceRevision);
  const grade = buildAugmentationCatalog(selected).books[0].parts[0].grades["5-sinif"];
  assert.equal(grade.hintOverlayRevision, selected[0].hintOverlayRevision);
  assert.ok(grade.url.includes(`p01-${s.sourceRevision}-${selected[0].hintOverlayRevision}.json`));
});

test("overlay import publishes revisioned source files and rejects stale input before writing", async () => {
  const root = await mkdtemp(join(tmpdir(), "rissor-overlay-"));
  try {
    const libraryRoot = join(root, "sourceLib");
    const assetsRoot = join(root, "assets");
    await mkdir(join(libraryRoot, "parts"), { recursive: true });
    await mkdir(join(assetsRoot, "tabiat-risalesi"), { recursive: true });
    const sourcePath = join(libraryRoot, "SveC_5sinif_tabiat-risalesi-p01-test.txt");
    const text = "Title\nSet - 1\n1. S: Question?\nC: one two three four five six. (6 words)\n";
    await writeFile(sourcePath, text);
    await writeFile(join(libraryRoot, "parts", "manifest.json"), JSON.stringify({ sourceFile: sourcePath }));
    await writeFile(join(assetsRoot, "tabiat-risalesi", "book.json"), JSON.stringify({ title: "Tabiat" }));
    await writeFile(join(assetsRoot, "tabiat-risalesi", "part-labels.json"), JSON.stringify({ p01: "Test" }));
    const raw = buildAugmentationSource({ bookSlug: "tabiat-risalesi", gradeSlug: "5-sinif", partNo: "p01", sourcePath, questionText: text });
    const question = raw.sets[0].questions[0];
    const overlayPath = join(root, "overlay.json");
    const overlay = { schemaVersion: 1, entries: [{ bookSlug: raw.bookSlug, sourcePartKey: "tabiat-risalesi:p01", gradeSlug: raw.gradeSlug, canonicalId: question.canonicalId, sourceRevision: raw.sourceRevision, answerSha256: createHash("sha256").update(question.answer).digest("hex"), selectedWordNumbers: [2] }] };
    await writeFile(overlayPath, JSON.stringify(overlay));
    const result = await importAugmentationBank({ libraryRoot, assetsRoot, bookSlug: raw.bookSlug, overlayPath });
    const grade = result.catalog.books[0].parts[0].grades[raw.gradeSlug];
    const path = join(assetsRoot, raw.bookSlug, "augmentation-bank", raw.gradeSlug, grade.url.split("/").at(-1));
    assert.deepEqual(JSON.parse(await readFile(path, "utf8")).sets[0].questions[0].selectedHintWordNumbers, [2]);
    const previousCatalog = await readFile(result.catalogPath, "utf8");
    overlay.entries[0].sourceRevision = "stale";
    await writeFile(overlayPath, JSON.stringify(overlay));
    await assert.rejects(importAugmentationBank({ libraryRoot, assetsRoot, bookSlug: raw.bookSlug, overlayPath }), /Stale overlay/);
    assert.equal(await readFile(result.catalogPath, "utf8"), previousCatalog);
    assert.equal(await readFile(sourcePath, "utf8"), text);
  } finally { await rm(root, { recursive: true, force: true }); }
});
