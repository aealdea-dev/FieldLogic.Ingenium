import requests
import sys
import json

class AniListClient:
    def __init__(self):
        self.url = 'https://graphql.anilist.co'

    def search(self, name, media_type="ANIME"):
        """Search for the Anime or Manga"""
        query = '''
        query ($search: String, $type: MediaType) {
        Page (page:1 perPage: 5) {
        media (search: $search, type: $type) {
        id
        title { romaji english }
        description
        status
        }
        }
        }
        '''
        variables = {'search': name, 'type': media_type}
        try:
            response = requests.post(self.url, json={'query': query, 'variables': variables}, timeout=10)
            response.raise_for_status()
            response_json = response.json()
        except requests.exceptions.RequestException as e:
            print(f"Network Error: {str(e)}", file=sys.stderr)
            return []
        
        if 'errors' in response_json:
            # Print to stderr so C# picks it up as an error
            print(f"GraphQL Error: {json.dumps(response_json['errors'])}", file=sys.stderr)
            return []

        # Safe navigation
        data = response_json.get('data')
        if not data:
            return []
            
        page = data.get('Page')
        if not page:
            return []
            
        return page.get('media', [])


if __name__ == '__main__':
    if len(sys.argv) > 1:
        search_term = sys.argv[1]
        client = AniListClient()
        results = client.search(search_term)
        print(json.dumps(results, indent=2))
    else:
        print(json.dumps({"error": "No search term provided."}))
