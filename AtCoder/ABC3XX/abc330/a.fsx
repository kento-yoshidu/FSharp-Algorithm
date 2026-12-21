// https://atcoder.jp/contests/abc330/tasks/abc330_a

let fn _n l a =
    a
    |> Array.filter (fun a -> a >= l)
    |> Array.length

printfn "%i" (fn 5 60 [| 60; 20; 100; 90; 40 |])
//=> 3

printfn "%i" (fn 4 80 [| 79; 78; 77; 76 |])
//=> 0

printfn "%i" (fn 10 50 [| 31; 41; 59; 26; 53; 58; 97; 93; 23; 84 |])
//=> 6
