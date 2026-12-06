// https://atcoder.jp/contests/abc332/tasks/abc332_a

let fn _n s k pq =
    let total =
        pq
        |> Array.sumBy (fun (p, q) -> p * q)

    if total >= s then
        total
    else
        total + k

printfn "%i" (fn 2 2000 500 [| 1000, 1; 100, 6 |])
//=> 2100

printfn "%i" (fn 3 2000 500 [| 1000, 1; 100, 6; 5000, 1 |])
//=> 6600

printfn "%i" (fn 2 2000 500 [| 1000, 1; 1000, 1 |])
//=> 2000
