// https://atcoder.jp/contests/abc270/tasks/abc270_a

let fn a b =
    a ||| b

printfn "%i" (fn 1 2)
//=> 3

printfn "%i" (fn 5 3)
//=> 7

printfn "%i" (fn 0 0)
//=> 0
