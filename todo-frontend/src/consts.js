import "react";

const url = import.meta.env.VITE_ENDPOINT_URL || "http://localhost:7040";

// ensure trailing / is removed
export const API_URL = url.replace(/\/$/, "");
