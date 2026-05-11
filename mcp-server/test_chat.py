from chat_service import ask_llm

try:

    response = ask_llm(
        "Give one budgeting tip for students."
    )

    print("\nAI RESPONSE:\n")
    print(response)

except Exception as e:

    print("\nERROR:\n")
    print(e)