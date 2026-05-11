from fastmcp import FastMCP

from tools.expenses_tool import get_expenses
from tools.analytics_tool import get_category_breakdown
from tools.ml_tool import predict_spending
from tools.group_tool import get_group_balances

# MCP Server Initialization
mcp = FastMCP("Xpensit MCP Server")


# ---------------------------------------------------
# HEALTH CHECK TOOL
# ---------------------------------------------------

@mcp.tool()
def health_check():
    """
    Check if MCP server is running.
    """

    return {
        "status": "healthy",
        "service": "Xpensit MCP"
    }


# ---------------------------------------------------
# EXPENSES TOOL
# ---------------------------------------------------

@mcp.tool()
def getExpenses(userId: int):
    """
    Get recent expenses for a user.
    """

    return get_expenses(userId)


# ---------------------------------------------------
# CATEGORY BREAKDOWN TOOL
# ---------------------------------------------------

@mcp.tool()
def getCategoryBreakdown(userId: int):
    """
    Get expense category breakdown for a user.
    """

    return get_category_breakdown(userId)


# ---------------------------------------------------
# ML PREDICTION TOOL
# ---------------------------------------------------

@mcp.tool()
def predictSpending(
    userId: int,
    category: str,
    prevAmount: float,
    rollingAvg: float,
    frequency: int
):
    """
    Predict future spending using ML model.
    """

    return predict_spending(
        userId,
        category,
        prevAmount,
        rollingAvg,
        frequency
    )


# ---------------------------------------------------
# GROUP BALANCE TOOL
# ---------------------------------------------------

@mcp.tool()
def getGroupBalances(groupId: int):
    """
    Get simplified balances for a group.
    """

    return get_group_balances(groupId)


# ---------------------------------------------------
# RUN MCP SERVER
# ---------------------------------------------------

if __name__ == "__main__":
    mcp.run()