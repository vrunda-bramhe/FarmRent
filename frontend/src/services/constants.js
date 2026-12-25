// The 36 districts of Maharashtra (same list as Models/Districts.cs)
export const DISTRICTS = [
  'Ahilyanagar', 'Akola', 'Amravati', 'Beed', 'Bhandara', 'Buldhana',
  'Chandrapur', 'Chhatrapati Sambhajinagar', 'Dharashiv', 'Dhule', 'Gadchiroli', 'Gondia',
  'Hingoli', 'Jalgaon', 'Jalna', 'Kolhapur', 'Latur', 'Mumbai City',
  'Mumbai Suburban', 'Nagpur', 'Nanded', 'Nandurbar', 'Nashik', 'Palghar',
  'Parbhani', 'Pune', 'Raigad', 'Ratnagiri', 'Sangli', 'Satara',
  'Sindhudurg', 'Solapur', 'Thane', 'Wardha', 'Washim', 'Yavatmal',
]

export const CATEGORIES = ['Tractor', 'Harvester', 'Tillage', 'Seeder', 'Sprayer', 'Irrigation', 'Trailer', 'Other']

// Today's date as YYYY-MM-DD in the user's local time
export function getToday() {
  return new Date().toLocaleDateString('en-CA')
}

// Show a broken image link as the placeholder
export function showPlaceholder(event) {
  event.target.onerror = null
  event.target.src = '/no-image.svg'
}
