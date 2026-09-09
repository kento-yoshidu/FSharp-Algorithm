// https://atcoder.jp/contests/abc275/tasks/abc275_a

let fn _n h =
        (h
        |> Array.mapi (fun i x -> i, x)
        |> Array.maxBy snd
        |> fst) + 1

printfn "%i" (fn 3 [| 50; 80; 70 |])
//=> 2

printfn "%i" (fn 1 [| 1000000000 |])
//=> 1

printfn "%i" (fn 10 [| 22; 75; 26; 45; 72; 81; 47; 29; 97; 2 |])
//=> 9
