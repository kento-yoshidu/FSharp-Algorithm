// https://atcoder.jp/contests/abc271/tasks/abc271_a

let fn n =
    sprintf "%02X" n

printfn "%s" (fn 99)
//=> 63

printfn "%s" (fn 12)
//=> 0C

printfn "%s" (fn 0)
//=> 00

printfn "%s" (fn 255)
//=> FF
