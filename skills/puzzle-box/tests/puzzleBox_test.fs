FeatureScript 3149;
import(path : "onshape/std/common.fs", version : "3149.0");
import(path : "puzzleBox.fs", version : "");
import(path : "../tests/testing.fs", version : "");

function checkMoves(moves is string)
{
    const sizes = boxSizes(40 * millimeter, 70 * millimeter, 0.3 * millimeter);
    checkPath(groovePath(parseMoves(moves), sizes), sizes);
}

function errorFrom(moves is string) returns string
{
    return expectThrows(function() { checkMoves(moves); });
}

export function testDefaultMovesWork()
{
    checkMoves("left 60, pull 20, right 120, push 10, right 60, pull");
    // A spiral passes over itself without touching
    checkMoves("left 200, pull 10, left 200, pull");
}

export function testCapitalsAndSpacing()
{
    checkMoves("  Left 60 ,Pull");
    expectEqual(parseMoves("Left 60,pull 7.5,right 30, pull")[1], { "word" : "pull", "amount" : 7.5 });
}

export function testCrossingIsRefused()
{
    // The groove crosses its own "right 120" on the way out
    expectContains(errorFrom("left 60, pull 20, right 120, push 10, left 60, pull"), "cross");
    // Meets its first pull from the other side, around the back of the tube
    expectContains(errorFrom("right 100, pull 20, left 300, push 10, left 60, pull"), "cross");
    expectContains(errorFrom("left 60, pull 5, right 60, pull"), "cross");
    expectContains(errorFrom("left 350, pull"), "meets itself");
}

export function testBadMovesAreRefused()
{
    expectContains(errorFrom("left 60, pull 20"), "last move");
    expectContains(errorFrom("left, pull"), "needs a number");
    expectContains(errorFrom("left 60, right 20, pull"), "must be a twist");
    expectContains(errorFrom("jump 60, pull"), "isn't a move");
    expectContains(errorFrom("left 60, pull 20, right 60, push 30, right 60, pull"), "lower than closed");
    expectContains(errorFrom("left 60, pull 80, right 60, pull"), "too early");
}

function checkBoth(moves is string, deadEnds is string)
{
    const sizes = boxSizes(40 * millimeter, 70 * millimeter, 0.7 * millimeter);
    const path = groovePath(parseMoves(moves), sizes);
    checkDeadEnds(path, parseDeadEnds(deadEnds, path), sizes);
}

function deadEndError(deadEnds is string) returns string
{
    return expectThrows(function() { checkBoth("left 60, pull 20, right 120, push 10, right 60, pull", deadEnds); });
}

export function testDeadEndsLengthenCuts()
{
    const sizes = boxSizes(40 * millimeter, 70 * millimeter, 0.7 * millimeter);
    const path = groovePath(parseMoves("left 60, pull 20, right 120, push 10, right 60, pull"), sizes);
    checkBoth("left 60, pull 20, right 120, push 10, right 60, pull", "after 2 left 40, after 3 pull 15");
    checkBoth("left 60, pull", "  ");
    const cuts = grooveCuts(path, parseDeadEnds("after 2 left 40, After 3 Pull 15, after 3 right 20", path));
    expectEqual(size(cuts), 6);
    // Move 3 now runs from dead end 1 to dead end 3, and move 4 starts at the top of dead end 2
    expectTolerantEquals(cuts[2].from.angle, 100 * degree);
    expectTolerantEquals(cuts[2].to.angle, -80 * degree);
    expectTolerantEquals(cuts[3].from.height - path[3].height, 15 * millimeter);
}

export function testBadDeadEndsAreRefused()
{
    expectContains(deadEndError("after 2 right 40"), "real path");
    expectContains(deadEndError("after 2 push 5"), "real path");
    expectContains(deadEndError("after 2 left 200"), "shortcut");
    expectContains(deadEndError("after 3 right 60"), "shortcut");
    expectContains(deadEndError("after 3 pull 40"), "off the tube");
    expectContains(deadEndError("after 6 left 20"), "after moves 1 to 5");
    expectContains(deadEndError("after 3 pull 15, after 3 pull 10"), "nearly touch");
    expectContains(deadEndError("left 20"), "Can't read");
}

export function testPinClearsTheGroove()
{
    const sizes = boxSizes(40 * millimeter, 70 * millimeter, 0.3 * millimeter);
    expectTolerantEquals(sizes.outerRadius * 2, 52.6 * millimeter);
    // At the bottom of the groove, 45 degree sides leave 2 mm of its 6 mm width
    expectTolerantEquals(2 * grooveHalfWidth(sizes, sizes.tubeRadius - 2 * millimeter), 2 * millimeter);
}
