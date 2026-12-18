// https://atcoder.jp/contests/abc274/tasks/abc274_a

open System

let fn a b =
    Math.Round(float b / float a, 3, MidpointRounding.AwayFromZero)

printfn "%.3f" (fn 7 4)
//=> 0.571

printfn "%.3f" (fn 7 3)
//=> 0.429

printfn "%.3f" (fn 2 1)
//=> 0.500

printfn "%.3f" (fn 10 10)
//=> 1.000

printfn "%.3f" (fn 1 0)
//=> 0.000
