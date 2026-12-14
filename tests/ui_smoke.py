import os
from pathlib import Path
from playwright.sync_api import sync_playwright, expect

def check_layout(page):
    assert page.evaluate('document.documentElement.scrollWidth <= innerWidth + 1'), 'Horizontal overflow'

def run(page, base):
    page.goto(base+'/?demo=1',wait_until='networkidle')
    expect(page.locator('.task-row')).to_have_count(5)
    page.get_by_role('button',name='New task').click()
    page.get_by_label('Task title').fill('Review keyboard navigation')
    page.get_by_label('Description',exact=True).fill('Check the dialog and keyboard focus.')
    page.get_by_label('Due date').fill('2027-01-15')
    page.get_by_role('button',name='Save task').click()
    expect(page.locator('#total')).to_have_text('6')
    page.get_by_role('button',name='Edit Review keyboard navigation').click()
    page.get_by_label('Task title').fill('Review accessible navigation')
    page.get_by_role('button',name='Save task').click()
    page.get_by_role('checkbox',name='Mark Review accessible navigation complete',exact=True).click()
    expect(page.locator('#completed')).to_have_text('2')
    page.locator('.filters [data-filter=done]').click()
    expect(page.locator('.task-row')).to_have_count(2)
    page.get_by_role('button',name='Remove Review accessible navigation').click()
    page.get_by_role('button',name='Remove task',exact=True).click()
    expect(page.locator('#total')).to_have_text('5')
    page.locator('.filters [data-filter=all]').click()
    page.locator('#search').fill('API contract')
    expect(page.locator('.task-row')).to_have_count(1)
    page.locator('#search').fill('')
    page.reload(wait_until='networkidle')
    expect(page.locator('#total')).to_have_text('5')
    for width in [360,390,768,1440]:
        page.set_viewport_size({'width':width,'height':900});check_layout(page)
    page.get_by_role('button',name='Use account').click()
    expect(page.locator('#auth-dialog')).to_be_visible()
    page.get_by_role('button',name='Close sign-in').click()


def main():
    with sync_playwright() as p:
        browser = p.chromium.launch(executable_path=os.environ.get('CHROMIUM_PATH', '/usr/bin/chromium'), headless=True, args=['--no-sandbox'])
        page = browser.new_page(viewport={'width':1440,'height':1000})
        errors=[]
        page.on('pageerror', lambda error: errors.append(str(error)))
        run(page, os.environ.get('BASE_URL', 'http://127.0.0.1:8771'))
        assert not errors, errors
        browser.close()

if __name__ == '__main__':
    main()
