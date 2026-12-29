# Toolkit

Runs FeatureScript (Onshape's modeling language) without Onshape, so the puzzle box can be built on your own computer.

- `src/` comes from [FRCDesignApp](https://github.com/frcdesign/FRCDesignApp) at commit de920fd (MIT, © Alex Kempen, see `LICENSE`).
  Only the modules a build uses are here. `src/cli/config.ts` was rewritten for this skill; the others are unchanged.
  `../tests/testing.fs` is from there too.
- `std/` is the part of Onshape's FeatureScript Standard Library that a build reads, version 2960 (MIT, © PTC Inc., see `std/LICENSE.txt`).

`npm ci` downloads the other packages. One of them, [brepkit-wasm](https://www.npmjs.com/package/brepkit-wasm), does the solid modeling
and is licensed **AGPL-3.0**. It isn't copied into this repo. Using it yourself is fine; check its terms before you distribute it or
offer it as an online service.
