// Example: Node.js (Express) serverless function for pizza event submission
// Deploy to Vercel, Azure Functions, or AWS Lambda

const fetch = require('node-fetch');

module.exports = async (req, res) => {
  if (req.method !== 'POST') {
    res.status(405).send('Method Not Allowed');
    return;
  }
  const { dateTime, place, what } = req.body;
  if (!dateTime || !place || !what) {
    res.status(400).send('Missing fields');
    return;
  }
  // TODO: Securely store your GitHub token in environment variables
  const GITHUB_TOKEN = process.env.GITHUB_TOKEN;
  const repo = 'kilasuit/dayswithoutpizza';
  const workflow = 'site/.github/workflows/update-pizza-date.yml';
  const apiUrl = `https://api.github.com/repos/${repo}/actions/workflows/update-pizza-date.yml/dispatches`;
  const payload = {
    ref: 'main',
    inputs: { dateTime, place, what }
  };
  const response = await fetch(apiUrl, {
    method: 'POST',
    headers: {
      'Authorization': `Bearer ${GITHUB_TOKEN}`,
      'Accept': 'application/vnd.github+json',
      'Content-Type': 'application/json'
    },
    body: JSON.stringify(payload)
  });
  if (response.ok) {
    res.status(200).send('Pizza event submitted!');
  } else {
    res.status(500).send('Failed to trigger workflow');
  }
};
