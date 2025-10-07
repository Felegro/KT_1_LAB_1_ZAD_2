open System

let rec factorial x =
    if x <= 1 then
        1
    else
        x * factorial (x - 1)

[<EntryPoint>]
let main argv =
    printf "Введите неотрицательное целое число: "
    let n = Console.ReadLine() |> int
    let res = factorial n
    printfn "Факториал %d = %d" n res
    0
