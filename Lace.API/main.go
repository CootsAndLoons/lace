package main

import (
	"context"
	"encoding/json"
	"log"
	"net/http"

	baml "LaceAPI/baml_client"
)

type ProcessRequest struct {
	Input       string `json:"input"`
	CurrentDate string `json:"currentDate"`
	CurrentTime string `json:"currentTime"`
}

func main() {
	mux := http.NewServeMux()

	mux.HandleFunc("POST /api/process", func(w http.ResponseWriter, r *http.Request) {
		var req ProcessRequest
		if err := json.NewDecoder(r.Body).Decode(&req); err != nil {
			http.Error(w, "invalid request body", http.StatusBadRequest)
			return
		}

		if req.Input == "" {
			http.Error(w, "input is required", http.StatusBadRequest)
			return
		}

		result, err := baml.ProcessUserInput(context.Background(), req.Input, req.CurrentDate, req.CurrentTime)
		if err != nil {
			log.Printf("BAML error: %v", err)
			http.Error(w, "failed to process input", http.StatusInternalServerError)
			return
		}

		w.Header().Set("Content-Type", "application/json")
		w.Header().Set("Access-Control-Allow-Origin", "*")
		json.NewEncoder(w).Encode(result)
	})

	mux.HandleFunc("OPTIONS /api/process", func(w http.ResponseWriter, r *http.Request) {
		w.Header().Set("Access-Control-Allow-Origin", "*")
		w.Header().Set("Access-Control-Allow-Methods", "POST, OPTIONS")
		w.Header().Set("Access-Control-Allow-Headers", "Content-Type")
		w.WriteHeader(http.StatusNoContent)
	})

	log.Println("Lace API listening on :8081")
	log.Fatal(http.ListenAndServe(":8081", mux))
}
