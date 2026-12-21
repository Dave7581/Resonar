# Rollback

Close Unity and preserve any unrelated edits before changing branches. Run git status and git branch --show-current. Never discard pending work to perform rollback.

For a clean committed migration, switch to main to return to the unchanged branch, or create a separate inspection branch from 143e275. Run git lfs pull and reopen in Unity 6000.7.0f1. Verify SampleScene and the original Assets/echolocation/testScene/SonarShader.unity.

To undo a committed migration while retaining subsequent work, create a recovery branch from the affected tip and run git revert with the migration commit SHA from git log. Resolve any rename conflicts using FolderMigrationReport.md and preserve the original sidecars. Use git revert --abort if resolution is uncertain. Repeat MigrationTestingChecklist.md using the restored paths. Keep main unchanged during review.

For staged work with no commit, first preserve it in a local branch commit after reviewing the staged diff, then follow the branch-switch procedure. Avoid hard resets and workspace cleanup commands.
