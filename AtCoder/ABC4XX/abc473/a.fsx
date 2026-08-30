// https://atcoder.jp/contests/abc473/tasks/abc473_a

let fn n a =
    a
    |> Array.skip (n / 2)
    |> Array.sum

printfn "%i" (fn 8 [| 1; 3; 7; 8; 4; 2; 5; 6 |])
//=> 17

printfn "%i" (fn 2 [| 1; 100 |])
//=> 100

printfn "%i" (fn 10 [| 31; 41; 59; 26; 53; 58; 97; 93; 23; 84 |])
//=> 355
