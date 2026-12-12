// https://atcoder.jp/contests/abc331/tasks/abc331_a

let fn month day y m d =
    if m = month && d = day then
        sprintf "%i %i %i" (y + 1) 1 1
    elif d = day then
        sprintf "%i %i %i" y (m + 1) 1
    else
        sprintf "%i %i %i" y m (d + 1)

printfn "%s" (fn 12 30 2023 12 30)
//=> 2024 1 1

printfn "%s" (fn 36 72 6789 23 45)
//=> 6789 23 46

printfn "%s" (fn 12 30 2012 6 20)
//=> 2012 6 21
