from database import execute_query

def get_expenses(user_id: int):

    query = """
    SELECT TOP 10
        Id,
        Amount,
        Category,
        CreatedAt
    FROM PersonalExpenses
    WHERE UserId = ?
    ORDER BY CreatedAt DESC
    """

    df = execute_query(query, [user_id])

    expenses = df.to_dict(orient="records")

    return {
        "success": True,
        "count": len(expenses),
        "expenses": expenses
    }