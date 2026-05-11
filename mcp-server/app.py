from fastapi import FastAPI
from pydantic import BaseModel

from agent import process_query

app = FastAPI()


class ChatRequest(BaseModel):
    userId: int
    message: str


@app.post("/chat")
def chat(request: ChatRequest):

    response = process_query(
        request.userId,
        request.message
    )

    return {
        "success": True,
        "response": response
    }