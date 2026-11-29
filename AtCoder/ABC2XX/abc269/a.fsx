// https://atcoder.jp/contests/abc269/tasks/abc269_a

let fn a b c d =
    (a + b) * (c - d), "Takahashi"

printfn "%A" (fn 1 2 5 3)
//=> 6 Takahashi

printfn "%A" (fn 10 -20 30 -40)
//=> -700 Takahashi

printfn "%A" (fn 100 100 100 -100)
//=> 40000 Takahashi
