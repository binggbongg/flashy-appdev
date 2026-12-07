# FlashyWorkbench Synchronization Policy

## Purpose

Provide a consistent synchronization strategy for
FlashyWorkbench, Google Sheets, and Anki.

## Record Identity

- Flashcard UUIDs are stable local identifiers.
- Google Sheets mappings use stable row identifiers.
- Spreadsheet row numbers are location hints only.
- Anki mappings use collection-specific note IDs.
- Identical flashcard content does not establish identity.
- External identifiers must be scoped to their connection.
- Unverified record relationships require review.

## Content Snapshots

Snapshot schema version: 1.

The common snapshot contains:

- Question
- Answer
- Explanation
- Deck name
- Tag names

Local IDs, timestamps, archive flags, external IDs,
content versions, and scheduling data are maintained
separately from comparable content.

## Normalization

- Normalize line endings to LF.
- Preserve question and answer whitespace.
- Preserve capitalization and HTML.
- Normalize blank explanations to null.
- Trim deck names and tag names.
- Remove exact duplicate tag names.
- Sort tags using ordinal comparison.

## Synchronization Decisions

- NoChanges
- ImportExternal
- ExportLocal
- UpdateBaseline
- Conflict
- RequiresReview

## Three-Way Comparison

Compare local and external content against the last
successful synchronization baseline.

If only local content changed, recommend export.

If only external content changed, recommend import.

If both sources changed to identical content,
recommend updating the baseline.

If both sources changed differently, record a conflict.

## First-Time Synchronization

Verified identical records may establish a baseline.

Different records without a previous baseline
require review.

Discovery and initial import are separate operations
from synchronization of established mappings.

## Missing and Archived Records

Missing records must not trigger automatic deletion
or recreation.

Failed API requests must not be interpreted as
missing records.

Archived flashcards require a separate lifecycle
policy.

## Database Write Coordination

All local workbench modifications must participate
in WorkbenchWriteLock.

External API requests must occur outside database
write transactions.

Revalidate local versions, mapping identity,
archive state, and relevant snapshot content before
applying synchronization changes.

## Baseline Management

A comparison decision alone must not update
LastSyncedContentJson.

Advance a mapping baseline only after the relevant
synchronization operation has been verified.

Store baselines independently for each connection
and mapping.

## Anki Data Protection

- Preserve existing Anki note IDs where possible.
- Do not delete and recreate mapped notes automatically.
- Do not overwrite scheduling data as ordinary content.
- Import review history separately.
- Unsupported note types and media require explicit handling.

## External Representation

Each integration adapter must define which content
fields it can reliably represent and round-trip.

Do not treat an unsupported external field as an
instruction to erase local content.

The shared snapshot is a logical content model,
not a guarantee that every provider can represent
every field without transformation.

## Current Stage

Phase 5.1A implements content snapshots,
normalization, JSON serialization, comparison,
and automated unit tests.

No external synchronization writes are performed
during this stage.