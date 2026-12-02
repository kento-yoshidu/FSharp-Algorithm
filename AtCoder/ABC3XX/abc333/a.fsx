// https://atcoder.jp/contests/abc333/tasks/abc333_a

let fn n =
    String.replicate n (string n)

printfn "%s" (fn 3)
//=> 333

printfn "%s" (fn 9)
//=> 999999999
