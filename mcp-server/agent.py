from chat_service import (
    ask_llm,
    choose_tool
)

from tools.expenses_tool import get_expenses

from tools.analytics_tool import (
    get_category_breakdown
)

from tools.ml_tool import predict_spending


def process_query(user_id: int, query: str):

    tool = choose_tool(query)

    print("Selected Tool:", tool)

    # =========================
    # EXPENSE TOOL
    # =========================

    if "expenses" in tool:

        expenses = get_expenses(user_id)

        prompt = f"""
        User Query:
        {query}

        Expense Data:
        {expenses}

        Give a helpful financial response.
        """

        return ask_llm(prompt)

    # =========================
    # ANALYTICS TOOL
    # =========================

    elif "analytics" in tool:

        breakdown = get_category_breakdown(
            user_id
        )

        prompt = f"""
        User Query:
        {query}

        Category Breakdown:
        {breakdown}

        Analyze the user's spending habits.
        """

        return ask_llm(prompt)

    # =========================
    # PREDICTION TOOL
    # =========================

    elif "prediction" in tool:

        prediction = predict_spending(
            user_id=user_id,
            category="Food",
            prev_amount=200,
            rolling_avg=250,
            frequency=5
        )

        prompt = f"""
        User Query:
        {query}

        ML Prediction:
        {prediction}

        Explain the prediction clearly.
        """

        return ask_llm(prompt)

    # =========================
    # FALLBACK
    # =========================

    else:

        return ask_llm(query)