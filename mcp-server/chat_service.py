import ollama


# =========================================
# BASIC LLM RESPONSE
# =========================================

def ask_llm(prompt: str):

    response = ollama.chat(
        model='mistral',
        messages=[
            {
                'role': 'user',
                'content': prompt
            }
        ]
    )

    return response['message']['content']


# =========================================
# AI TOOL ROUTER
# =========================================

def choose_tool(query: str):

    prompt = f"""
    You are an intelligent AI routing system.

    Your job is to decide which backend tool
    should handle the user's query.

    AVAILABLE TOOLS:

    1. expenses
       -> Fetch recent user expenses

    2. analytics
       -> Analyze category-wise spending habits

    3. prediction
       -> Predict future spending using ML

    RULES:

    - ONLY return ONE WORD
    - Do NOT explain
    - Do NOT give sentences

    VALID OUTPUTS:
    expenses
    analytics
    prediction

    USER QUERY:
    {query}
    """

    response = ask_llm(prompt)

    return response.strip().lower()