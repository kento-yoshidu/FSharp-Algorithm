// https://atcoder.jp/contests/abc273/tasks/abc273_a

let rec calc n total =
    if n = 0 then
        total
    else
        calc (n - 1) (total * n)

let fn n =
    calc n 1

printfn "%i" (fn 2)
//=> 2

printfn "%i" (fn 3)
//=> 6

printfn "%i" (fn 0)
//=> 1

printfn "%i" (fn 10)
//=> 3628800
