FeatureScript 3149;
import(path : "onshape/std/common.fs", version : "3149.0");

export enum PuzzleBoxView
{
    annotation { "Name" : "Closed" }
    CLOSED,
    annotation { "Name" : "Ready to print" }
    PRINT
}

export const INSIDE_DIAMETER_BOUNDS =
{
    (meter) : [0.015, 0.04, 0.2],
    (centimeter) : 4,
    (millimeter) : 40,
    (inch) : 1.575
} as LengthBoundSpec;

export const INSIDE_HEIGHT_BOUNDS =
{
    (meter) : [0.015, 0.07, 0.3],
    (centimeter) : 7,
    (millimeter) : 70,
    (inch) : 2.756
} as LengthBoundSpec;

export const GAP_BOUNDS =
{
    // The most is 0.9 mm, plus a hair so that rounding doesn't refuse 0.9 itself.
    (meter) : [0.00005, 0.0007, 0.000901],
    (centimeter) : 0.07,
    (millimeter) : 0.7,
    (inch) : 0.0276
} as LengthBoundSpec;

// The groove and the pin share this shape. Sides slope at 45 degrees, so they print without supports.
const GROOVE_DEPTH = 2 * millimeter;
const GROOVE_WIDTH = 6 * millimeter;
const TUBE_WALL_BEHIND_GROOVE = 1.6 * millimeter;
const LID_WALL = 2.4 * millimeter;
const FLOOR_THICKNESS = 2 * millimeter;
const BASE_HEIGHT = 8 * millimeter;
// The least material left between two parts of the groove, or between the groove and the end of the tube.
const LEAST_WALL = 1.2 * millimeter;
// How far cuts run past the surfaces they cut through, as cuts ending exactly on a surface can fail.
const OVERCUT = 0.5 * millimeter;
// Upright grooves have flat floors. At the same depth they would only just touch the curved floors, which fails to cut.
const STRAIGHT_EXTRA_DEPTH = 0.1 * millimeter;

annotation { "Feature Type Name" : "Puzzle Box",
        "Feature Type Description" : "A round box whose lid only comes off with the right twists, pulls and pushes." }
export const puzzleBox = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "View", "UIHint" : UIHint.HORIZONTAL_ENUM }
        definition.view is PuzzleBoxView;

        annotation { "Name" : "Fit test", "Default" : false,
                    "Description" : "Makes a short box with two moves, to check the gap on your printer." }
        definition.fitTest is boolean;

        if (!definition.fitTest)
        {
            annotation { "Name" : "Moves", "Default" : "left 60, pull 20, right 120, push 10, right 60, pull",
                        "Description" : "Twists are in degrees, pulls and pushes in millimeters. End with a pull that has no number." }
            definition.moves is string;

            annotation { "Name" : "Dead ends", "Default" : "after 2 left 40, after 3 pull 15",
                        "Description" : "Wrong turns that stop. 'after 2 left 40' lets the lid twist left after move 2. Leave empty for none." }
            definition.deadEnds is string;

            annotation { "Name" : "Inside height" }
            isLength(definition.insideHeight, INSIDE_HEIGHT_BOUNDS);
        }

        annotation { "Name" : "Inside diameter" }
        isLength(definition.insideDiameter, INSIDE_DIAMETER_BOUNDS);

        annotation { "Name" : "Gap", "Description" : "The space between the tube and the lid, on each side." }
        isLength(definition.gap, GAP_BOUNDS);
    }
    {
        const moves = definition.fitTest ? "left 45, pull" : definition.moves;
        const insideHeight = definition.fitTest ? 15 * millimeter : definition.insideHeight;
        const sizes = boxSizes(definition.insideDiameter, insideHeight, definition.gap);
        const path = groovePath(parseMoves(moves), sizes);
        checkPath(path, sizes);
        const deadEnds = parseDeadEnds(definition.fitTest ? "" : definition.deadEnds, path);
        checkDeadEnds(path, deadEnds, sizes);

        buildTube(context, id + "tube", sizes, grooveCuts(path, deadEnds));
        buildLid(context, id + "lid", sizes);
        const tube = qBodyType(qCreatedBy(id + "tube", EntityType.BODY), BodyType.SOLID);
        const lid = qBodyType(qCreatedBy(id + "lid", EntityType.BODY), BodyType.SOLID);

        if (definition.view == PuzzleBoxView.PRINT)
        {
            // The lid prints upside down, beside the tube.
            const flip = rotationAround(line(vector(0, 0, 0) * meter, vector(1, 0, 0)), 180 * degree);
            opTransform(context, id + "flipLid", {
                        "bodies" : lid,
                        "transform" : transform(vector(2 * sizes.outerRadius + 10 * millimeter, 0 * meter, sizes.top)) * flip
                    });
        }

        setProperty(context, { "entities" : tube, "propertyType" : PropertyType.NAME, "value" : "Puzzle box tube" });
        setProperty(context, { "entities" : lid, "propertyType" : PropertyType.NAME, "value" : "Puzzle box lid" });
        setProperty(context, { "entities" : tube, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.85, 0.65, 0.35) });
        setProperty(context, { "entities" : lid, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.25, 0.4, 0.55) });
    }, { "view" : PuzzleBoxView.CLOSED, "fitTest" : false, "moves" : "left 60, pull 20, right 120, push 10, right 60, pull",
            "deadEnds" : "after 2 left 40, after 3 pull 15", "insideHeight" : 70 * millimeter, "insideDiameter" : 40 * millimeter, "gap" : 0.7 * millimeter });

// Every size the two parts share. Heights are from the bottom of the closed box.
export function boxSizes(insideDiameter is ValueWithUnits, insideHeight is ValueWithUnits, gap is ValueWithUnits) returns map
{
    const insideRadius = insideDiameter / 2;
    const tubeRadius = insideRadius + TUBE_WALL_BEHIND_GROOVE + GROOVE_DEPTH;
    const lidInsideRadius = tubeRadius + gap;
    const tubeTop = FLOOR_THICKNESS + insideHeight;
    return {
            "insideRadius" : insideRadius,
            "tubeRadius" : tubeRadius,
            "lidInsideRadius" : lidInsideRadius,
            "outerRadius" : lidInsideRadius + LID_WALL,
            "gap" : gap,
            "tubeTop" : tubeTop,
            "top" : tubeTop + gap + FLOOR_THICKNESS,
            // Where the pin sits when the box is closed.
            "pinHeight" : BASE_HEIGHT + GROOVE_WIDTH / 2 + LEAST_WALL
        };
}

// Turns "left 60, pull 20, ..., pull" into an array of maps with "word" and "amount" (undefined for the last pull).
export function parseMoves(text is string) returns array
{
    var moves = [];
    for (var part in splitByRegexp(text, ","))
    {
        const found = match(part, "\\s*([A-Za-z]+)\\s*([0-9]*\\.?[0-9]*)\\s*");
        if (!found.hasMatch)
        {
            throw regenError("Can't read the move '" ~ part ~ "'. Write moves like: left 60, pull 20, right 120, pull", ["moves"]);
        }
        const word = moveWord(found.captures[1], "moves");
        const digits = found.captures[2];
        moves = append(moves, { "word" : word, "amount" : (digits == "" || digits == ".") ? undefined : stringToNumber(digits) });
    }

    const last = size(moves) - 1;
    if (moves[last].word != "pull" || moves[last].amount != undefined)
    {
        throw regenError("The last move must be 'pull' with no number, to take the lid off.", ["moves"]);
    }
    for (var i = 0; i < last; i += 1)
    {
        if (moves[i].amount == undefined || moves[i].amount == 0)
        {
            throw regenError("Move " ~ (i + 1) ~ " (" ~ moves[i].word ~ ") needs a number after it.", ["moves"]);
        }
        if (isTwist(moves[i]) == isTwist(moves[i + 1]))
        {
            throw regenError("Moves " ~ (i + 1) ~ " and " ~ (i + 2) ~ " must be a twist and a pull or push, in either order.", ["moves"]);
        }
    }
    return moves;
}

function moveWord(text is string, parameter is string) returns string
{
    for (var word in ["left", "right", "pull", "push"])
    {
        const first = substring(word, 0, 1);
        const anyCase = { "l" : "[Ll]", "r" : "[Rr]", "p" : "[Pp]" }[first] ~ substring(word, 1);
        if (match(text, anyCase).hasMatch)
        {
            return word;
        }
    }
    throw regenError("'" ~ text ~ "' isn't a move. Use left, right, pull or push.", [parameter]);
}

function isTwist(move is map) returns boolean
{
    return move.word == "left" || move.word == "right";
}

// The corners of the path the pin follows around the tube, each with an "angle" and a "height".
// Left is counterclockwise seen from above, the way a jar lid loosens.
export function groovePath(moves is array, sizes is map) returns array
{
    var path = [{ "angle" : 0 * degree, "height" : sizes.pinHeight }];
    for (var move in moves)
    {
        const from = path[size(path) - 1];
        path = append(path, move.amount == undefined ? { "angle" : from.angle, "height" : sizes.tubeTop } : moveFrom(from, move));
    }
    return path;
}

function moveFrom(from is map, move is map) returns map
{
    var to = from;
    if (move.word == "left")
        to.angle += move.amount * degree;
    else if (move.word == "right")
        to.angle -= move.amount * degree;
    else if (move.word == "push")
        to.height -= move.amount * millimeter;
    else
        to.height += move.amount * millimeter;
    return to;
}

// Turns "after 2 left 40, ..." into an array of maps with "after" (how many moves come first), "from" and "to".
export function parseDeadEnds(text is string, path is array) returns array
{
    var deadEnds = [];
    if (match(text, "\\s*").hasMatch)
    {
        return deadEnds;
    }
    for (var part in splitByRegexp(text, ","))
    {
        const found = match(part, "\\s*[Aa]fter\\s+([0-9]+)\\s+([A-Za-z]+)\\s+([0-9]+\\.?[0-9]*)\\s*");
        if (!found.hasMatch)
        {
            throw regenError("Can't read the dead end '" ~ part ~ "'. Write dead ends like: after 2 left 40, after 3 pull 15", ["deadEnds"]);
        }
        const after = stringToNumber(found.captures[1]);
        if (after < 1 || after > size(path) - 2)
        {
            throw regenError("A dead end can come after moves 1 to " ~ (size(path) - 2) ~ ", not " ~ after ~ ".", ["deadEnds"]);
        }
        const move = { "word" : moveWord(found.captures[2], "deadEnds"), "amount" : stringToNumber(found.captures[3]) };
        deadEnds = append(deadEnds, { "after" : after, "from" : path[after], "to" : moveFrom(path[after], move) });
    }
    return deadEnds;
}

// Refuses a path that leaves the tube, or that comes close enough to itself to give a shortcut.
export function checkPath(path is array, sizes is map)
{
    const highest = sizes.tubeTop - GROOVE_WIDTH / 2 - LEAST_WALL;
    const last = size(path) - 1;
    for (var i = 1; i < last; i += 1)
    {
        if (path[i].height < sizes.pinHeight - TOLERANCE.zeroLength * meter)
        {
            throw regenError("Move " ~ i ~ " pushes the lid lower than closed. Use a smaller push, or a bigger pull before it.", ["moves"]);
        }
        if (path[i].height > highest + TOLERANCE.zeroLength * meter)
        {
            throw regenError("Move " ~ i ~ " pulls the lid off the tube too early. Use a smaller pull or a taller box.", ["moves"]);
        }
    }

    for (var i = 0; i < last; i += 1)
    {
        const first = flatSegment(path[i], path[i + 1], sizes);
        if (first.right - first.left > 2 * PI * sizes.tubeRadius - GROOVE_WIDTH - LEAST_WALL)
        {
            throw regenError("Move " ~ (i + 1) ~ " twists so far that the groove meets itself.", ["moves"]);
        }
        for (var j = i + 1; j < last; j += 1)
        {
            if (nearlyTouch(first, flatSegment(path[j], path[j + 1], sizes), j == i + 1, sizes))
            {
                throw regenError("Moves " ~ (i + 1) ~ " and " ~ (j + 1) ~ " cross or nearly touch, which makes a shortcut. Change a direction or distance.", ["moves"]);
            }
        }
    }
}

// Refuses a dead end that leaves the tube, follows the real path, or comes close enough to any groove to give a shortcut.
export function checkDeadEnds(path is array, deadEnds is array, sizes is map)
{
    const highest = sizes.tubeTop - GROOVE_WIDTH / 2 - LEAST_WALL;
    for (var i = 0; i < size(deadEnds); i += 1)
    {
        const deadEnd = deadEnds[i];
        const name = "Dead end " ~ (i + 1);
        if (deadEnd.to.height < sizes.pinHeight - TOLERANCE.zeroLength * meter || deadEnd.to.height > highest + TOLERANCE.zeroLength * meter)
        {
            throw regenError(name ~ " runs off the tube. Use a smaller distance.", ["deadEnds"]);
        }
        if (sameWay(deadEnd, path[deadEnd.after - 1]) || sameWay(deadEnd, path[deadEnd.after + 1]))
        {
            throw regenError(name ~ " follows the real path. Send it another way.", ["deadEnds"]);
        }

        const flat = flatSegment(deadEnd.from, deadEnd.to, sizes);
        for (var j = 0; j < size(path) - 1; j += 1)
        {
            const meets = j == deadEnd.after - 1 || j == deadEnd.after;
            if (nearlyTouch(flat, flatSegment(path[j], path[j + 1], sizes), meets, sizes))
            {
                throw regenError(name ~ " crosses or nearly touches move " ~ (j + 1) ~ ", which makes a shortcut. Use a smaller distance.", ["deadEnds"]);
            }
        }
        for (var j = 0; j < i; j += 1)
        {
            const other = deadEnds[j];
            const meets = other.after == deadEnd.after && !sameWay(deadEnd, other.to);
            if (nearlyTouch(flat, flatSegment(other.from, other.to, sizes), meets, sizes))
            {
                throw regenError("Dead ends " ~ (j + 1) ~ " and " ~ (i + 1) ~ " cross or nearly touch. Use smaller distances.", ["deadEnds"]);
            }
        }
    }
}

// Whether a dead end sets off from its corner in the direction of another point in line with it.
function sameWay(deadEnd is map, point is map) returns boolean
{
    const from = deadEnd.from;
    return (deadEnd.to.angle - from.angle) * (point.angle - from.angle) > 0 * degree ^ 2
        || (deadEnd.to.height - from.height) * (point.height - from.height) > 0 * meter ^ 2;
}

// Whether two stretches of groove leave too little wall between them. Ones that "meet" share a corner, which is fine.
function nearlyTouch(first is map, second is map, meet is boolean, sizes is map) returns boolean
{
    const around = 2 * PI * sizes.tubeRadius;
    // Compare with copies a full turn away too, as the tube is round.
    for (var turn = -10; turn <= 10; turn += 1)
    {
        if (meet && turn == 0)
            continue;
        const across = max([second.left + turn * around - first.right, first.left - second.right - turn * around, 0 * meter]);
        const up = max([second.bottom - first.top, first.bottom - second.top, 0 * meter]);
        if (sqrt(across ^ 2 + up ^ 2) < GROOVE_WIDTH + LEAST_WALL - TOLERANCE.zeroLength * meter)
        {
            return true;
        }
    }
    return false;
}

// The stretches of groove to cut, one per move. A dead end is always in line with the move before or after
// its corner, so it lengthens that move's cut.
export function grooveCuts(path is array, deadEnds is array) returns array
{
    var cuts = [];
    for (var i = 0; i < size(path) - 1; i += 1)
    {
        cuts = append(cuts, { "from" : path[i], "to" : path[i + 1] });
    }
    for (var deadEnd in deadEnds)
    {
        const before = deadEnd.after - 1;
        const twists = deadEnd.from.angle != deadEnd.to.angle;
        if (twists == (path[before].angle != path[before + 1].angle))
            cuts[before].to = deadEnd.to;
        else
            cuts[before + 1].from = deadEnd.to;
    }
    return cuts;
}

// The groove between two corners with the tube unrolled flat.
function flatSegment(a is map, b is map, sizes is map) returns map
{
    const start = a.angle / radian * sizes.tubeRadius;
    const end = b.angle / radian * sizes.tubeRadius;
    return { "left" : min(start, end), "right" : max(start, end), "bottom" : min(a.height, b.height), "top" : max(a.height, b.height) };
}

function buildTube(context is Context, id is Id, sizes is map, cuts is array)
{
    cylinderBetween(context, id + "base", 0 * meter, BASE_HEIGHT, sizes.outerRadius);
    cylinderBetween(context, id + "wall", FLOOR_THICKNESS, sizes.tubeTop, sizes.tubeRadius);
    const tube = qCreatedBy(id + "base", EntityType.BODY);
    opBoolean(context, id + "join", {
                "tools" : qUnion([solidFrom(id + "base"), solidFrom(id + "wall")]),
                "operationType" : BooleanOperationType.UNION
            });
    cylinderBetween(context, id + "inside", FLOOR_THICKNESS, sizes.tubeTop + OVERCUT, sizes.insideRadius);
    cut(context, id + "hollow", qBodyType(tube, BodyType.SOLID), solidFrom(id + "inside"));

    // Each cut runs past its corners so that neighbors join. It stops just short of the groove's
    // full half width, so the two don't share an edge on the tube's surface.
    const past = GROOVE_WIDTH / 2 - 0.1 * millimeter;
    for (var i = 0; i < size(cuts); i += 1)
    {
        const a = cuts[i].from;
        const b = cuts[i].to;
        const cutId = id + ("move" ~ i);
        if (a.angle == b.angle)
        {
            const top = i == size(cuts) - 1 ? sizes.tubeTop + OVERCUT : max(a.height, b.height) + past;
            cutStraight(context, cutId, sizes, a.angle, min(a.height, b.height) - past, top);
        }
        else
        {
            const pastAngle = past / sizes.tubeRadius * radian;
            cutAround(context, cutId, sizes, a.height, min(a.angle, b.angle) - pastAngle, max(a.angle, b.angle) + pastAngle);
        }
        cut(context, cutId + "cut", qBodyType(tube, BodyType.SOLID), solidFrom(cutId));
    }
}

function buildLid(context is Context, id is Id, sizes is map)
{
    // The lid rests on the base when closed.
    cylinderBetween(context, id + "outside", BASE_HEIGHT, sizes.top, sizes.outerRadius);
    cylinderBetween(context, id + "inside", BASE_HEIGHT - OVERCUT, sizes.top - FLOOR_THICKNESS, sizes.lidInsideRadius);
    const lid = solidFrom(id + "outside");
    cut(context, id + "hollow", lid, solidFrom(id + "inside"));

    buildPin(context, id + "pin", sizes);
    opBoolean(context, id + "addPin", {
                "tools" : qUnion([lid, solidFrom(id + "pin")]),
                "operationType" : BooleanOperationType.UNION
            });
}

// A cone pointing at the middle of the box, narrower than the groove by the gap on every side.
function buildPin(context is Context, id is Id, sizes is map)
{
    const tip = sizes.tubeRadius - GROOVE_DEPTH + sizes.gap;
    const root = sizes.lidInsideRadius + LID_WALL / 2;
    const middle = vector(0 * meter, 0 * meter, sizes.pinHeight);
    const sketchPlane = plane(middle, vector(0, -1, 0), vector(1, 0, 0));
    const profile = newSketchOnPlane(context, id + "profile", { "sketchPlane" : sketchPlane });
    const tipRadius = grooveHalfWidth(sizes, tip) - sizes.gap;
    const rootRadius = grooveHalfWidth(sizes, root) - sizes.gap;
    drawPolygon(profile, [vector(tip, 0 * meter), vector(root, 0 * meter), vector(root, rootRadius), vector(tip, tipRadius)]);
    opRevolve(context, id + "cone", {
                "entities" : qSketchRegion(id + "profile"),
                "axis" : line(middle, vector(1, 0, 0)),
                "angleForward" : 360 * degree
            });
    opDeleteBodies(context, id + "deleteProfile", { "entities" : qCreatedBy(id + "profile", EntityType.BODY) });
}

// Half the groove's width at a distance from the center of the tube.
export function grooveHalfWidth(sizes is map, radius is ValueWithUnits) returns ValueWithUnits
{
    return GROOVE_WIDTH / 2 + radius - sizes.tubeRadius;
}

function cutStraight(context is Context, id is Id, sizes is map, angle is ValueWithUnits, bottom is ValueWithUnits, top is ValueWithUnits)
{
    const outward = vector(cos(angle), sin(angle), 0);
    const profile = newSketchOnPlane(context, id + "profile", {
                "sketchPlane" : plane(vector(0 * meter, 0 * meter, bottom), vector(0, 0, 1), outward)
            });
    drawGroove(profile, sizes, 0 * meter, GROOVE_DEPTH + STRAIGHT_EXTRA_DEPTH);
    opExtrude(context, id + "cutter", {
                "entities" : qSketchRegion(id + "profile"),
                "direction" : vector(0, 0, 1),
                "endBound" : BoundingType.BLIND,
                "endDepth" : top - bottom
            });
    opDeleteBodies(context, id + "deleteProfile", { "entities" : qCreatedBy(id + "profile", EntityType.BODY) });
}

function cutAround(context is Context, id is Id, sizes is map, height is ValueWithUnits, start is ValueWithUnits, end is ValueWithUnits)
{
    const outward = vector(cos(start), sin(start), 0);
    const up = vector(0, 0, 1);
    const profile = newSketchOnPlane(context, id + "profile", {
                "sketchPlane" : plane(vector(0, 0, 0) * meter, cross(outward, up), outward)
            });
    drawGroove(profile, sizes, height, GROOVE_DEPTH);
    opRevolve(context, id + "cutter", {
                "entities" : qSketchRegion(id + "profile"),
                "axis" : line(vector(0, 0, 0) * meter, up),
                "angleForward" : end - start
            });
    opDeleteBodies(context, id + "deleteProfile", { "entities" : qCreatedBy(id + "profile", EntityType.BODY) });
}

// The groove's cross section, with x the distance from the center of the tube.
function drawGroove(profile is Sketch, sizes is map, middle is ValueWithUnits, depth is ValueWithUnits)
{
    const bottom = sizes.tubeRadius - depth;
    const top = sizes.tubeRadius + OVERCUT;
    const bottomHalf = grooveHalfWidth(sizes, bottom);
    const topHalf = grooveHalfWidth(sizes, top);
    drawPolygon(profile, [vector(bottom, middle - bottomHalf), vector(top, middle - topHalf), vector(top, middle + topHalf), vector(bottom, middle + bottomHalf)]);
}

function drawPolygon(sketch is Sketch, points is array)
{
    skPolyline(sketch, "polygon", { "points" : append(points, points[0]) });
    skSolve(sketch);
}

function cylinderBetween(context is Context, id is Id, bottom is ValueWithUnits, top is ValueWithUnits, radius is ValueWithUnits)
{
    fCylinder(context, id, {
                "bottomCenter" : vector(0 * meter, 0 * meter, bottom),
                "topCenter" : vector(0 * meter, 0 * meter, top),
                "radius" : radius
            });
}

function solidFrom(id is Id) returns Query
{
    return qBodyType(qCreatedBy(id, EntityType.BODY), BodyType.SOLID);
}

function cut(context is Context, id is Id, target is Query, tool is Query)
{
    opBoolean(context, id, { "targets" : target, "tools" : tool, "operationType" : BooleanOperationType.SUBTRACTION });
}
