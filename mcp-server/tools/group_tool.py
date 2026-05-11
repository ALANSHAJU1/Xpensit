import requests

API_BASE_URL = "https://localhost:5206/api"


def get_group_balances(group_id: int):

    try:

        response = requests.get(
            f"{API_BASE_URL}/groups/{group_id}/balances",
            verify=False
        )

        data = response.json()

        return {
            "success": True,
            "balances": data
        }

    except Exception as e:

        return {
            "success": False,
            "message": str(e)
        }