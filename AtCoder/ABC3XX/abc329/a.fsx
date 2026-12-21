// https://atcoder.jp/contests/abc329/tasks/abc329_a

let fn s =
    s
    |> Seq.map string
    |> String.concat " "

printfn "%s" (fn "ABC")
//=> A B C

printfn "%s" (fn "ZZZZZZZ")
//=> Z Z Z Z Z Z Z

printfn "%s" (fn "OOXXOO")
//=> O O X X O O
