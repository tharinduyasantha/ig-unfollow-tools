// Configuration
const username = (typeof window !== 'undefined'
    ? (prompt('Enter the Instagram username (without @):') || '')
    : ''
  ).trim();
  
  if (!username) {
    console.warn('No username provided. Aborting.');
    throw new Error('USERNAME_REQUIRED');
  }
  
  const FOLLOWERS_QUERY_HASH = "c76146de99bb02f6415203be841dd25a";
  const FOLLOWING_QUERY_HASH = "d04b0a864b4b54837c0d870b0e77e076";
  
  // Initialize arrays
  let followers = [];
  let followings = [];
  let dontFollowMeBack = [];
  let iDontFollowBack = [];
  
  (async () => {
    try {
      console.log(`Process started! Give it a couple of seconds`);
  
      // Get user ID
      const userQueryRes = await fetch(
        `https://www.instagram.com/web/search/topsearch/?query=${username}`
      );
  
      const userQueryJson = await userQueryRes.json();
      const userId = userQueryJson.users.find(u => u.user.username === username)?.user?.pk;
  
      if (!userId) {
        throw new Error('User not found');
      }
  
      console.log(`User ID: ${userId}`);
  
      // Fetch followers
      let after = null;
      let has_next = true;
  
      while (has_next) {
        const response = await fetch(
          `https://www.instagram.com/graphql/query/?query_hash=${FOLLOWERS_QUERY_HASH}&variables=` +
            encodeURIComponent(
              JSON.stringify({
                id: userId,
                include_reel: true,
                fetch_mutual: true,
                first: 50,
                after: after,
              })
            )
        );
  
        const data = await response.json();
        const edges = data.data.user.edge_followed_by.edges;
        
        has_next = data.data.user.edge_followed_by.page_info.has_next_page;
        after = data.data.user.edge_followed_by.page_info.end_cursor;
        
        followers = followers.concat(
          edges.map(({ node }) => ({
            username: node.username,
            full_name: node.full_name,
            id: node.id
          }))
        );
      }
  
      console.log('==================== FOLLOWERS ====================');
      console.log('Total Followers:', followers.length);
      console.log('Followers List:', followers);
  
      // Fetch following
      after = null;
      has_next = true;
  
      while (has_next) {
        const response = await fetch(
          `https://www.instagram.com/graphql/query/?query_hash=${FOLLOWING_QUERY_HASH}&variables=` +
            encodeURIComponent(
              JSON.stringify({
                id: userId,
                include_reel: true,
                fetch_mutual: true,
                first: 50,
                after: after,
              })
            )
        );
  
        const data = await response.json();
        const edges = data.data.user.edge_follow.edges;
        
        has_next = data.data.user.edge_follow.page_info.has_next_page;
        after = data.data.user.edge_follow.page_info.end_cursor;
        
        followings = followings.concat(
          edges.map(({ node }) => ({
            username: node.username,
            full_name: node.full_name,
            id: node.id
          }))
        );
      }
  
      console.log('==================== FOLLOWING ====================');
      console.log('Total Following:', followings.length);
      console.log('Following List:', followings);
  
      // Calculate relationships
      dontFollowMeBack = followings.filter((following) => 
        !followers.find((follower) => follower.username === following.username)
      );
  
      console.log('==================== DON\'T FOLLOW ME BACK ====================');
      console.log('Total Who Don\'t Follow Back:', dontFollowMeBack.length);
      console.log('Don\'t Follow Back List:', dontFollowMeBack);
  
      iDontFollowBack = followers.filter((follower) => 
        !followings.find((following) => following.username === follower.username)
      );
  
      console.log('==================== I DON\'T FOLLOW BACK ====================');
      console.log('Total I Don\'t Follow Back:', iDontFollowBack.length);
      console.log('I Don\'t Follow Back List:', iDontFollowBack);
  
      console.log('==================== CLICKABLE OBJECTS ====================');
      console.log('Click on any of these objects to expand and view the full list:');
      console.log({
        FOLLOWERS: {
          total: followers.length,
          list: followers
        },
        FOLLOWING: {
          total: followings.length,
          list: followings
        },
        DONT_FOLLOW_BACK: {
          total: dontFollowMeBack.length,
          list: dontFollowMeBack
        },
        I_DONT_FOLLOW_BACK: {
          total: iDontFollowBack.length,
          list: iDontFollowBack
        }
      });
  
    } catch (err) {
      console.log('Error:', err.message);
      console.log('Full error:', err);
    }
  })();