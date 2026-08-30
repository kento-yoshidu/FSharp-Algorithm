// https://atcoder.jp/contests/abc272/tasks/abc272_a

let fn n a =
    a |> Array.sum

printfn "%i" (fn 3 [| 2; 7; 2 |])
//=> 11

printfn "%i" (fn 1 [| 3 |])
//=> 3
