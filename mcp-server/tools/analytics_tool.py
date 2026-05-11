from database import execute_query

def get_category_breakdown(user_id: int):

    query = """
    SELECT
        Category,
        SUM(Amount) AS Total
    FROM PersonalExpenses
    WHERE UserId = ?
    GROUP BY Category
    ORDER BY Total DESC
    """

    df = execute_query(query, [user_id])

    categories = df.to_dict(orient="records")

    return {
        "success": True,
        "categories": categories
    }