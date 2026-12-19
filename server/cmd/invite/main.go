// Command invite verifies two clients against an explicit local QA endpoint.
// From server: go run ./cmd/invite -url ws://127.0.0.1:4644/v1
package main

import (
	"flag"
	"fmt"
	"os"

	"trollers-town/server/internal/invite"
)

func main() {
	address := flag.String("url", "", "WebSocket local de QA, obligatorio")
	flag.Parse()
	if err := invite.Run(*address); err != nil {
		fmt.Fprintln(os.Stderr, err)
		os.Exit(1)
	}
	fmt.Println("OK · relevo del anfitrión hasta cerrar · 5 plazas en ambos modos · sexta entrada bloqueada y readmitida al liberarse una plaza · sala 3 · enlace caducado rechazado · dos apodos Unicode · extrema · botiquines · sala liberada")
}
