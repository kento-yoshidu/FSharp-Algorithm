// https://atcoder.jp/contests/abc474/tasks/abc474_a

let fn x =
    match x with
    | 1 -> 2
    | _ -> x - 1

printfn "%i" (fn 1)
//=> 2

printfn "%i" (fn 2)
//=> 1

printfn "%i" (fn 3)
//=> 2
