// https://atcoder.jp/contests/abc276/tasks/abc276_a

let fn s =
    s
    |> Array.ofSeq
    |> Array.tryFindIndexBack ((=) 'a')
    |> Option.map ((+) 1)
    |> Option.defaultValue -1

printfn "%i" (fn "abcdaxayz")
//=> 7

printfn "%i" (fn "bcbbbz")
//=> -1

printfn "%i" (fn "aaaaa")
//=> 5
