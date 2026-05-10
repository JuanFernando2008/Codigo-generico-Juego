module App.Menu

open System
open System.Threading

open App.Utils
open App.Types

type MenuState =
| Active
| Terminated


type State = {
    MenuState: MenuState
    X: int
    Y: int
    CurSorSelection: int
    CursorX: int
    Commands: (Command * string) array
    RedrawScreen: bool
}

let initialState = {
    MenuState = Active
    X = 20
    Y = 10
    CurSorSelection = 0
    CursorX = 18
    Commands = [|
        NewRockSim,"Simulacion de Roca"
        NewMonsterSim, "Simulacion de Monstruo"
        NewSaludo,"Modulo de Saludo"
        Exit,"Salir"
    |]
    RedrawScreen = true
}

let drawMenu state =
    state.Commands
    |> Array.iteri (fun i (_,legend) ->
        displayMessage state.X (state.Y+i) ConsoleColor.Cyan legend
    )
    displayMessage state.CursorX (state.Y+state.CurSorSelection) ConsoleColor.Yellow "*"

let updateMenuKeyboard (key:ConsoleKeyInfo) state =
    let newState =
        match key.Key with 
        | ConsoleKey.UpArrow -> {state with CurSorSelection = max 0 (state.CurSorSelection-1)}
        | ConsoleKey.DownArrow -> {state with CurSorSelection = min (state.Commands.Length-1) (state.CurSorSelection+1)}
        | ConsoleKey.Enter -> {state with MenuState = Terminated}
        | _ -> state

    if newState <> state then 
        {newState with RedrawScreen = true}
    else
        state

let pipeline = [||]

let keyboardPipeline = [| updateMenuKeyboard |]

let drawPipeline = [| drawMenu |]

let needToRedraw state = state.RedrawScreen

let clearRedraw state = {state with RedrawScreen = false}

let isProgrammingRunning state = state.MenuState = Active

let mostrar() =
    let oldForeground = Console.ForegroundColor
    Console.CursorVisible <- false

    let state =
        initialState
        |> createMainLoop pipeline isProgrammingRunning keyboardPipeline drawPipeline needToRedraw clearRedraw

    Console.CursorVisible <- true
    Console.ForegroundColor <- oldForeground
    Console.Clear()
    fst state.Commands[state.CurSorSelection]