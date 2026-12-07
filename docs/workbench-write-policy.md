# FlashyWorkbench Write Coordination Policy

## Purpose

Coordinate workbench writes performed by interactive
application services and future synchronization workers.

## Participating services

- DeckService
- FlashcardService
- TagService
- FlashcardBulkService
- Future Google Sheets synchronization writers
- Future Anki synchronization writers

## Transaction rules

1. Resolve a trusted application user ID.
2. Create a new AppDbContext.
3. Begin WorkbenchWriteLock.BeginAsync.
4. Acquire the user-specific advisory lock.
5. Retrieve the latest database state.
6. Validate ownership and expected content versions.
7. Validate deck archive state and tag ownership.
8. Apply database changes.
9. Increment affected flashcard versions when required.
10. Save changes.
11. Commit the transaction.

## Content version rules

- New flashcards start at version 1.
- Actual content changes increment the version once.
- Unchanged records retain their existing versions.
- Tag assignment changes increment the card version.
- Tag renaming and deletion increment affected versions.
- Individual card archiving increments the card version.
- Parent deck archiving does not modify card versions.

## External synchronization rules

- Do not recreate mapped Anki notes unnecessarily.
- Preserve Anki card scheduling and review information.
- Perform external network requests outside the write lock.
- Keep locked database transactions short.
- Revalidate local state before committing imported changes.
- Record synchronization conflicts instead of silently
  overwriting incompatible content.
- Do not automatically retry stale user edits.
- Treat interrupted external writes as potentially
  having an uncertain outcome.

## Limitations

Advisory locks are cooperative. Direct SQL operations
or services that bypass this policy are not coordinated.

Database transactions do not automatically make external
Google Sheets or Anki operations atomic.

All future synchronization writers must explicitly
participate in this policy.