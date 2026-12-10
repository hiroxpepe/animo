# Two scripts that nothing uses are in the top folder

> A point to make better, found on 2026-12-10 at commit `b5f72ce`.
> Nothing in the repository was changed. The master decides.

## What stands

| No. | File | What it is | Named by |
| --- | --- | --- | --- |
| 1 | `project_all_code.ps1` | A script that puts all the code in one file | no other file |
| 2 | `project_to_zip.ps1` | A script that makes one packed file of the project | no other file |

This repository is a Unity package. Every file in its top folder goes
into each game that takes the package. `briko` has the same two files.

## Why it is a problem

The two files go into every game with the package, and do no work
there.

## A way to put it right

The master says if the two are still in use on his PC. If they are,
they can be kept in a folder that ends in `~`, which Unity does not
read. If not, they come out.

## Near tasks

None is open for this.

## How it was measured

`git ls-files` for the top folder, and `git grep -l -F <name>` for
each file.
