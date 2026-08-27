// https://atcoder.jp/contests/abc472/tasks/abc472_a

let fn s =
    s
    |> String.map (fun c ->
        if c = 'A' then
            c
        else
            '.'
        )

printfn "%s" (fn "ATCODER")
//=> A......

printfn "%s" (fn "BANANA")
//=> .A.A.A

printfn "%s" (fn "CORRECT")
//=> .......
