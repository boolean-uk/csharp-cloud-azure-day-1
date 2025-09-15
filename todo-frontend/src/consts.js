import "react";

const url = import.meta.env.VITE_ENDPOINT_URL || "/api";

// ensure trailing / is removed
export const API_URL = url.replace(/\/$/, "");
